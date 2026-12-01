using HotelBooking.Domain.Entities;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<OperationResult<List<AuditLog>>> GetRecentAsync(string? entityName, int take);
        Task<OperationResult<List<AuditLog>>> GetByEntityAsync(string entityName, int entityId);
    }
}
