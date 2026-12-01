using HotelBooking.Application.DTOs.Audit;
using HotelBooking.Application.DTOs.Notification;
using HotelBooking.Application.DTOs.Reservation;

namespace HotelBooking.Web.Models
{
    public class ReservationDetailsViewModel
    {
        public ReservationDto Reservation { get; set; } = new();
        public List<NotificationDto> Notifications { get; set; } = new();
        public List<AuditLogDto> History { get; set; } = new();
    }
}