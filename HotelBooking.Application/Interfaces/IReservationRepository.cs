using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;


namespace HotelBooking.Application.Interfaces
{
    public interface IReservationRepository : IBaseRepository<Reservation>
    {
        Task<OperationResult<List<Reservation>>> GetOverlappingAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId = null);

        Task<OperationResult<List<Reservation>>> GetByGuestAsync(int guestId);

        Task<OperationResult<Reservation?>> GetWithDetailsAsync(int id);
    }
}
