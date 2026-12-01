using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IHotelRepository : IBaseRepository<Hotel>
    {
        Task<OperationResult<List<Hotel>>> GetActiveHotelsAsync();

        Task<OperationResult<Hotel?>> GetByNameAsync(string name);

    }
}
