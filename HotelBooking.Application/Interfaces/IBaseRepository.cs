using HotelBooking.Domain.Common;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IBaseRepository<T> where T : AuditEntity
    {
        Task<OperationResult<T?>> GetEntityByIdAsync(int id);
        Task<OperationResult<List<T>>> GetAllAsync();
        Task<OperationResult<T>> SaveEntityAsync(T entity);
        Task<OperationResult<T>> UpdateEntityAsync(T entity);
        Task<OperationResult<bool>> ExistsAsync(int id);
    }
}
