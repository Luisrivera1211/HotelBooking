using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs.Notification
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public NotificationType Type { get; set; }
        public string Channel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public NotificationStatus Status { get; set; }
        public int ReservationId { get; set; }
    }
}
