using HotelBooking.Infrastructure.Persistence;
using HotelBooking.Domain.Entities;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories
{
    public class FloorRepository : BaseRepository<Floor>, IFloorRepository
    {
        public FloorRepository(HotelBookingDbContext context) : base(context)
        { }

        protected override string? Validate(Floor floor)
        {
            if (floor.Number <= 0)
                return DataMessages.MustBePositive("Número");
            return null;
        }

        public async Task<OperationResult<List<Floor>>> GetByBlockIdAsync(int blockId)
        {
            try
            {
                if (blockId <= 0)
                    return OperationResult<List<Floor>>.Validation(DataMessages.InvalidId);

                var floors = await _context.Floors.AsNoTracking()
                    .Where(f => f.BlockId == blockId)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();
                return OperationResult<List<Floor>>.Ok(floors);
            }
            catch (Exception)
            {
                return OperationResult<List<Floor>>.Unexpected(DataMessages.QueryError);
            }
        }

        public async Task<OperationResult<bool>> ExistsActiveNumberAsync(int blockId, int number, int? excludeFloorId = null)
        {
            try
            {
                if (blockId <= 0)
                    return OperationResult<bool>.Validation(DataMessages.InvalidId);

                var query = _context.Floors.Where(f =>
                    f.BlockId == blockId && f.Number == number && f.IsActive);

                if (excludeFloorId.HasValue)
                    query = query.Where(f => f.Id != excludeFloorId.Value);

                return OperationResult<bool>.Ok(await query.AnyAsync());
            }
            catch (Exception)
            {
                return OperationResult<bool>.Unexpected(DataMessages.QueryError);
            }
        }
    }
}
