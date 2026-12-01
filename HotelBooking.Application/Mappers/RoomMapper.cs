using HotelBooking.Application.DTOs.Room;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Mappers
{
    public static class RoomMapper
    {
        public static RoomDto ToDto(Room room, RoomType type) => new()
        {
            Id = room.Id,
            FloorId = room.FloorId,
            RoomTypeId = room.RoomTypeId,
            Number = room.Number,
            Status = room.Status,
            Description = room.Description,
            Features = room.Features,
            RoomTypeName = type.Name,
            Capacity = type.Capacity,
            RatePerNight = type.RatePerNight
        };
    }
}
