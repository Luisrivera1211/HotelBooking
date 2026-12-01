using HotelBooking.Domain.Common;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities
{
    public sealed class Room : AuditEntity, IAuditable
    {
        public string Number { get; set; } = string.Empty;
        public RoomStatus Status { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Features { get; set; } = string.Empty;
        public int FloorId { get; set; }
        public int RoomTypeId { get; set; }
        public Floor Floor { get; set; } = null!;
        public RoomType RoomType { get; set; } = null!;
        public List<Reservation> Reservations { get; set; } = new();
        public bool IsAvailableForBooking => Status == RoomStatus.Available;
    }
}
