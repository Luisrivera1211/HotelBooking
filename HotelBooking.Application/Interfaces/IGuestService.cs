using HotelBooking.Application.DTOs.Employee;
using HotelBooking.Application.DTOs.Guest;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IGuestService
    {
        Task<OperationResult<GuestDto>> CreateAsync(CreateGuestDto dto);
        Task<OperationResult<GuestDto>> GetByIdAsync(int id);
        Task<OperationResult<GuestDto>> GetByDocumentAsync(string document);
        Task<OperationResult<List<GuestDto>>> GetAllAsync();
        Task<OperationResult<GuestDto>> UpdateAsync(int id, CreateGuestDto dto);
        Task<OperationResult<GuestDto>> RegisterAccountAsync(RegisterGuestAccountDto dto);
        Task<OperationResult<GuestDto>> LoginAsync(LoginDto dto);
    }
}
