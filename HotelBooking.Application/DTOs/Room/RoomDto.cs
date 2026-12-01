using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs.Room
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int FloorId { get; set; }
        public int RoomTypeId { get; set; }
        public string Number { get; set; } = string.Empty;
        public RoomStatus Status { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Features { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal RatePerNight { get; set; }
    }
}
