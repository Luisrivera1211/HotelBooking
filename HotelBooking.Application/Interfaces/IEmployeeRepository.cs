using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IEmployeeRepository : IBaseRepository<Employee>
    {
        Task<OperationResult<Employee?>> GetByEmailAsync(string email);
        Task<OperationResult<bool>> ExistsEmailAsync(string email, int? excludeEmployeeId = null);
    }
}
