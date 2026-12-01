using HotelBooking.Infrastructure.Persistence;
using HotelBooking.Domain.Entities;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories
{
    public class HotelRepository : BaseRepository<Hotel>, IHotelRepository
    {
        public HotelRepository(HotelBookingDbContext context) : base(context)
        { }

        protected override string? Validate(Hotel hotel)
        {
            if (string.IsNullOrWhiteSpace(hotel.Name))
                return DataMessages.Required("Nombre");
            if (hotel.Name.Length > 50)
                return DataMessages.TooLong("Nombre", 50);
            if (string.IsNullOrWhiteSpace(hotel.Address))
                return DataMessages.Required("Dirección");
            if (hotel.Address.Length > 100)
                return DataMessages.TooLong("Dirección", 100);
            if (hotel.Stars < 1 || hotel.Stars > 5)
                return "Las estrellas del hotel deben estar entre 1 y 5.";
            return null;
        }

        public async Task<OperationResult<List<Hotel>>> GetActiveHotelsAsync()
        {
            try
            {
                var hotels = await _context.Hotels
                    .AsNoTracking()
                    .Where(h => h.IsActive)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();
                return OperationResult<List<Hotel>>.Ok(hotels);
            }
            catch (Exception)
            {
                return OperationResult<List<Hotel>>.Unexpected(DataMessages.QueryError);
            }
        }

        public async Task<OperationResult<Hotel?>> GetByNameAsync(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return OperationResult<Hotel?>.Validation(DataMessages.Required("Nombre"));

                var hotel = await _context.Hotels
                    .AsNoTracking()
                    .FirstOrDefaultAsync(h => h.Name == name.Trim());
                return OperationResult<Hotel?>.Ok(hotel);
            }
            catch (Exception)
            {
                return OperationResult<Hotel?>.Unexpected(DataMessages.QueryError);
            }
        }
    }
}
