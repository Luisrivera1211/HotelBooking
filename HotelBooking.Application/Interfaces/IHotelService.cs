using HotelBooking.Application.DTOs.Hotels;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IHotelService
    {
        Task<OperationResult<HotelDto>> CreateAsync(CreateHotelDto dto);
        Task<OperationResult<HotelDto>> GetByIdAsync(int id);
        Task<OperationResult<List<HotelDto>>> GetAllAsync();
        Task<OperationResult<HotelDto>> UpdateAsync(int id, CreateHotelDto dto);
        Task<OperationResult<HotelDto>> SetActiveAsync(int id, bool isActive);
    }
}
