using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IGuestRepository : IBaseRepository<Guest>
    {
        Task<OperationResult<Guest?>> GetByDocumentAsync(string document);
        Task<OperationResult<Guest?>> GetByEmailWithAccountAsync(string email);
        Task<OperationResult<bool>> ExistsDocumentAsync(string document, int? excludeGuestId = null);
    }
}
