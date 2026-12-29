using FIXFLOW.DAL.Entities;
using FIXFLOW.Common.DTOs.Location;

namespace FIXFLOW.BLL.Mapping;

public static class LocationMapper
{
    public static Location ToEntity(CreateLocationDto dto)
    {
        return new Location
        {
            BuildingName = dto.BuildingName,
            FloorNumber = dto.FloorNumber,
            RoomNumber = dto.RoomNumber,
            Description = dto.Description
        };
    }

    public static void UpdateEntity(
        Location location,
        UpdateLocationDto dto)
    {
        location.BuildingName = dto.BuildingName;
        location.FloorNumber = dto.FloorNumber;
        location.RoomNumber = dto.RoomNumber;
        location.Description = dto.Description;
    }

    public static LocationResponseDto ToResponseDto(Location location)
    {
        return new LocationResponseDto
        {
            LocationId = location.LocationId,
            BuildingName = location.BuildingName,
            FloorNumber = location.FloorNumber,
            RoomNumber = location.RoomNumber,
            Description = location.Description
        };
    }
}