using HotelBooking.Application.DTOs.RoomType;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IRoomTypeService
    {
        Task<OperationResult<RoomTypeDto>> CreateAsync(CreateRoomTypeDto dto);
        Task<OperationResult<RoomTypeDto>> GetByIdAsync(int id);
        Task<OperationResult<List<RoomTypeDto>>> GetAllAsync();
        Task<OperationResult<RoomTypeDto>> UpdateAsync(int id, CreateRoomTypeDto dto);
    }
}
