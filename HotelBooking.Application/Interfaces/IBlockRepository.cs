using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IBlockRepository : IBaseRepository<Block>
    {
        Task<OperationResult<List<Block>>> GetByHotelIdAsync(int hotelId);
        Task<OperationResult<bool>> ExistsNameInHotelAsync(int hotelId, string name, int? excludeBlockId = null);

    }
}
