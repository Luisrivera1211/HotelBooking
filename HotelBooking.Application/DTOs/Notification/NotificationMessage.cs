using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.DTOs.Notification
{
    public record NotificationMessage(NotificationType Type, string Subject, string Summary, Domain.Entities.Reservation Reservation);
}
