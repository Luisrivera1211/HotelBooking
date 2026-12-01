using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface INotificationRepository : IBaseRepository<Notification>
    {
        Task<OperationResult<List<Notification>>> GetByReservationAsync(int reservationId);
        Task<OperationResult<bool>> ExistsSentAsync(int reservationId, NotificationType type, string channel);
    }
}
