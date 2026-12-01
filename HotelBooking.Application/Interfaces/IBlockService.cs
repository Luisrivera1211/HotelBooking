using HotelBooking.Application.DTOs.Block;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IBlockService
    {
        Task<OperationResult<BlockDto>> CreateAsync(CreateBlockDto dto);

        Task<OperationResult<BlockDto>> GetByIdAsync(int id);

        Task<OperationResult<List<BlockDto>>> GetByHotelAsync(int hotelId);

        Task<OperationResult<BlockDto>> UpdateAsync(int id, CreateBlockDto dto);

        Task<OperationResult<BlockDto>> SetActiveAsync(int id, bool isActive);

    }
}
