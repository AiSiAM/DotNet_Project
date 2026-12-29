using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.Ticket;

namespace FIXFLOW.BLL.Mapping;

public static class TicketMapper
{
    public static Ticket ToEntity(
        CreateTicketDto dto,
        string ticketNumber,
        DateTime createdAt,
        DateTime firstResponseDueAt,
        DateTime resolutionDueAt)
    {
        return new Ticket
        {
            TicketNumber = ticketNumber,
            Title = dto.Title,
            Description = dto.Description,
            RequesterUserId = dto.RequesterUserId,
            TicketCategoryId = dto.TicketCategoryId,
            AssetId = dto.AssetId,
            LocationId = dto.LocationId,
            SlaPolicyId = dto.SlaPolicyId,
            CreatedAt = createdAt,
            UpdatedAt = createdAt,
            Status = FIXFLOW.Common.Enums.TicketStatus.Open,
            FirstResponseDueAt = firstResponseDueAt,
            ResolutionDueAt = resolutionDueAt
        };
    }

    public static void UpdateEntity(
        Ticket ticket,
        UpdateTicketDto dto)
    {
        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.TicketCategoryId = dto.TicketCategoryId;
        ticket.AssetId = dto.AssetId;
        ticket.LocationId = dto.LocationId;
        ticket.UpdatedAt = DateTime.UtcNow;
    }

    public static TicketResponseDto ToResponseDto(Ticket ticket)
    {
        return new TicketResponseDto
        {
            TicketId = ticket.TicketId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            RequesterUserId = ticket.RequesterUserId,
            RequesterName = ticket.Requester.FullName,
            TicketCategoryId = ticket.TicketCategoryId,
            TicketCategoryName = ticket.TicketCategory.CategoryName,
            AssetId = ticket.AssetId,
            AssetName = ticket.Asset?.AssetName,
            AssetTag = ticket.Asset?.AssetTag,
            LocationId = ticket.LocationId,
            BuildingName = ticket.Location?.BuildingName,
            SlaPolicyId = ticket.SlaPolicyId,
            SlaPolicyName = ticket.SlaPolicy.PolicyName,
            Priority = ticket.SlaPolicy.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            FirstRespondedAt = ticket.FirstRespondedAt,
            FirstResponseDueAt = ticket.FirstResponseDueAt,
            ResolutionDueAt = ticket.ResolutionDueAt,
            ResolvedAt = ticket.ResolvedAt,
            ClosedAt = ticket.ClosedAt
        };
    }
}