using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FIXFLOW.DAL.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
    public DbSet<SlaPolicy> SlaPolicies => Set<SlaPolicy>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketAssignment> TicketAssignments => Set<TicketAssignment>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
    public DbSet<TicketStatusHistory> TicketStatusHistories => Set<TicketStatusHistory>();
    public DbSet<AssetMaintenanceRecord> AssetMaintenanceRecords => Set<AssetMaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Explicit Primary Keys
        modelBuilder.Entity<TicketAssignment>()
            .HasKey(x => x.AssignmentId);

        modelBuilder.Entity<TicketComment>()
            .HasKey(x => x.CommentId);

        modelBuilder.Entity<TicketAttachment>()
            .HasKey(x => x.AttachmentId);

        modelBuilder.Entity<TicketStatusHistory>()
            .HasKey(x => x.StatusHistoryId);

        modelBuilder.Entity<AssetMaintenanceRecord>()
            .HasKey(x => x.MaintenanceRecordId);
        // =========================
        // UNIQUE INDEXES
        // =========================

        modelBuilder.Entity<Department>()
            .HasIndex(d => d.DepartmentName)
            .IsUnique();

        modelBuilder.Entity<Technician>()
            .HasIndex(t => t.UserId)
            .IsUnique();

        modelBuilder.Entity<Technician>()
            .HasIndex(t => t.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<AssetCategory>()
            .HasIndex(a => a.CategoryName)
            .IsUnique();

        modelBuilder.Entity<Asset>()
            .HasIndex(a => a.AssetTag)
            .IsUnique();

        modelBuilder.Entity<TicketCategory>()
            .HasIndex(t => t.CategoryName)
            .IsUnique();

        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.TicketNumber)
            .IsUnique();

        // One active assignment per ticket
        modelBuilder.Entity<TicketAssignment>()
            .HasIndex(a => a.TicketId)
            .IsUnique()
            .HasFilter("[UnassignedAt] IS NULL");

        // =========================
        // DECIMAL PRECISION
        // =========================

        modelBuilder.Entity<AssetMaintenanceRecord>()
            .Property(m => m.Cost)
            .HasPrecision(18, 2);

        // =========================
        // DEPARTMENT - APP USER
        // =========================

        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Department)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // APP USER - TECHNICIAN
        // One-to-one
        // =========================

        modelBuilder.Entity<Technician>()
            .HasOne(t => t.User)
            .WithOne(u => u.Technician)
            .HasForeignKey<Technician>(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // ASSET RELATIONSHIPS
        // =========================

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.AssetCategory)
            .WithMany(c => c.Assets)
            .HasForeignKey(a => a.AssetCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.Location)
            .WithMany(l => l.Assets)
            .HasForeignKey(a => a.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // TICKET RELATIONSHIPS
        // =========================

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Requester)
            .WithMany(u => u.RequestedTickets)
            .HasForeignKey(t => t.RequesterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.TicketCategory)
            .WithMany(c => c.Tickets)
            .HasForeignKey(t => t.TicketCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Asset)
            .WithMany(a => a.Tickets)
            .HasForeignKey(t => t.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Location)
            .WithMany(l => l.Tickets)
            .HasForeignKey(t => t.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.SlaPolicy)
            .WithMany(s => s.Tickets)
            .HasForeignKey(t => t.SlaPolicyId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // TICKET ASSIGNMENT
        // =========================

        modelBuilder.Entity<TicketAssignment>()
            .HasOne(a => a.Ticket)
            .WithMany(t => t.Assignments)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketAssignment>()
            .HasOne(a => a.Technician)
            .WithMany(t => t.Assignments)
            .HasForeignKey(a => a.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketAssignment>()
            .HasOne(a => a.AssignedByUser)
            .WithMany(u => u.AssignmentsCreated)
            .HasForeignKey(a => a.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // TICKET COMMENTS
        // =========================

        modelBuilder.Entity<TicketComment>()
            .HasOne(c => c.Ticket)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketComment>()
            .HasOne(c => c.Author)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // TICKET ATTACHMENTS
        // =========================

        modelBuilder.Entity<TicketAttachment>()
            .HasOne(a => a.Ticket)
            .WithMany(t => t.Attachments)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketAttachment>()
            .HasOne(a => a.UploadedByUser)
            .WithMany(u => u.UploadedAttachments)
            .HasForeignKey(a => a.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // TICKET STATUS HISTORY
        // =========================

        modelBuilder.Entity<TicketStatusHistory>()
            .HasOne(h => h.Ticket)
            .WithMany(t => t.StatusHistory)
            .HasForeignKey(h => h.TicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TicketStatusHistory>()
            .HasOne(h => h.ChangedByUser)
            .WithMany(u => u.StatusChanges)
            .HasForeignKey(h => h.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // ASSET MAINTENANCE
        // =========================

        modelBuilder.Entity<AssetMaintenanceRecord>()
            .HasOne(m => m.Asset)
            .WithMany(a => a.MaintenanceRecords)
            .HasForeignKey(m => m.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssetMaintenanceRecord>()
            .HasOne(m => m.RelatedTicket)
            .WithMany(t => t.MaintenanceRecords)
            .HasForeignKey(m => m.RelatedTicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AssetMaintenanceRecord>()
            .HasOne(m => m.PerformedByTechnician)
            .WithMany(t => t.MaintenanceRecords)
            .HasForeignKey(m => m.PerformedByTechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // SEED DATA
        // =========================

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(
            2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Departments
        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                DepartmentId = 1,
                DepartmentName = "Computer Science",
                Description = "Computer Science and Engineering Department",
                IsActive = true,
                CreatedAt = seedDate
            },
            new Department
            {
                DepartmentId = 2,
                DepartmentName = "IT Support",
                Description = "Information Technology Support Department",
                IsActive = true,
                CreatedAt = seedDate
            },
            new Department
            {
                DepartmentId = 3,
                DepartmentName = "Administration",
                Description = "Administrative Department",
                IsActive = true,
                CreatedAt = seedDate
            }
        );

        // Asset Categories
        modelBuilder.Entity<AssetCategory>().HasData(
            new AssetCategory
            {
                AssetCategoryId = 1,
                CategoryName = "Computer",
                Description = "Desktop and laptop computers",
                IsActive = true
            },
            new AssetCategory
            {
                AssetCategoryId = 2,
                CategoryName = "Projector",
                Description = "Classroom and meeting room projectors",
                IsActive = true
            },
            new AssetCategory
            {
                AssetCategoryId = 3,
                CategoryName = "Printer",
                Description = "Office and laboratory printers",
                IsActive = true
            },
            new AssetCategory
            {
                AssetCategoryId = 4,
                CategoryName = "Network Device",
                Description = "Routers, switches and access points",
                IsActive = true
            }
        );

        // Ticket Categories
        modelBuilder.Entity<TicketCategory>().HasData(
            new TicketCategory
            {
                TicketCategoryId = 1,
                CategoryName = "Hardware",
                Description = "Hardware-related issues",
                IsActive = true
            },
            new TicketCategory
            {
                TicketCategoryId = 2,
                CategoryName = "Software",
                Description = "Software and application issues",
                IsActive = true
            },
            new TicketCategory
            {
                TicketCategoryId = 3,
                CategoryName = "Network",
                Description = "Internet and network issues",
                IsActive = true
            },
            new TicketCategory
            {
                TicketCategoryId = 4,
                CategoryName = "Classroom Equipment",
                Description = "Projector and classroom equipment issues",
                IsActive = true
            }
        );

        // SLA Policies
        modelBuilder.Entity<SlaPolicy>().HasData(
            new SlaPolicy
            {
                SlaPolicyId = 1,
                PolicyName = "Low Priority",
                Priority = TicketPriority.Low,
                FirstResponseTargetMinutes = 480,
                ResolutionTargetMinutes = 2880,
                IsActive = true,
                EffectiveFrom = seedDate
            },
            new SlaPolicy
            {
                SlaPolicyId = 2,
                PolicyName = "Medium Priority",
                Priority = TicketPriority.Medium,
                FirstResponseTargetMinutes = 240,
                ResolutionTargetMinutes = 1440,
                IsActive = true,
                EffectiveFrom = seedDate
            },
            new SlaPolicy
            {
                SlaPolicyId = 3,
                PolicyName = "High Priority",
                Priority = TicketPriority.High,
                FirstResponseTargetMinutes = 60,
                ResolutionTargetMinutes = 480,
                IsActive = true,
                EffectiveFrom = seedDate
            },
            new SlaPolicy
            {
                SlaPolicyId = 4,
                PolicyName = "Critical Priority",
                Priority = TicketPriority.Critical,
                FirstResponseTargetMinutes = 15,
                ResolutionTargetMinutes = 120,
                IsActive = true,
                EffectiveFrom = seedDate
            }
        );
    }
}