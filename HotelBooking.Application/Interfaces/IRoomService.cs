using HotelBooking.Application.DTOs.Room;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IRoomService
    {
        Task<OperationResult<RoomDto>> CreateAsync(CreateRoomDto dto);
        Task<OperationResult<RoomDto>> GetByIdAsync(int id);
        Task<OperationResult<List<RoomDto>>> GetByFloorAsync(int floorId);
        Task<OperationResult<RoomDto>> UpdateAsync(int id, CreateRoomDto dto);
        Task<OperationResult<RoomDto>> ChangeStatusAsync(int id, ChangeRoomStatusDto dto);
    }
}
