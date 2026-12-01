using HotelBooking.Application.DTOs.Audit;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IAuditService
    {
        Task<OperationResult<List<AuditLogDto>>> GetRecentAsync(string? entityName, int take = 200);

        Task<OperationResult<List<AuditLogDto>>> GetByEntityAsync(string entityName, int entityId);
    }
}
