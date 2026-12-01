using HotelBooking.Application.DTOs.Employee;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<OperationResult<EmployeeDto>> RegisterAsync(RegisterEmployeeDto dto);
        Task<OperationResult<EmployeeDto>> LoginAsync(LoginDto dto);
    }
}
