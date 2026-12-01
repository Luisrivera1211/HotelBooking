using HotelBooking.Application.DTOs.Notification;
using HotelBooking.Domain.Enums;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface INotificationService
    {
        Task<OperationResult<List<NotificationDto>>> NotifyAsync(int reservationId, NotificationType type);
        Task<OperationResult<List<NotificationDto>>> GetByReservationAsync(int reservationId);
    }
}
