using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IFloorRepository : IBaseRepository<Floor>
    {
        Task<OperationResult<List<Floor>>> GetByBlockIdAsync(int blockId);
        Task<OperationResult<bool>> ExistsActiveNumberAsync(int blockId, int number, int? excludeFloorId = null);
    }
}
