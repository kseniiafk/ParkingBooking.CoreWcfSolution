
using ParkingBooking.Contracts.DataContracts;
using ParkingBooking.Domain.Entities;

namespace ParkingBooking.Application.Mapping;

public static class RoomMappingExtensions
{
    public static RoomDto ToDto(this Room room)
    {
        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Location = room.Location,
            Capacity = room.Capacity,
            HasProjector = room.HasProjector,
            HasWhiteboard = room.HasWhiteboard,
            Description = room.Description
        };
    }
}
