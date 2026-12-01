using HotelBooking.Domain.Common;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Entities
{
    public sealed class Notification : AuditEntity, IAuditable
    {
        public NotificationType Type { get; set; }

        public string Channel { get; set; } = "Email";

        public string Message { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public NotificationStatus Status { get; set; }
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public Reservation Reservation { get; set; } = null!;
        public Guest Guest { get; set; } = null!;
    }
}
