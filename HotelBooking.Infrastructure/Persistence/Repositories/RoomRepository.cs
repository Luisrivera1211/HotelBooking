using HotelBooking.Infrastructure.Persistence;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Persistence.Repositories
{
    public class RoomRepository : BaseRepository<Room>, IRoomRepository
    {
        public RoomRepository(HotelBookingDbContext context) : base(context)
        { }

        protected override string? Validate(Room room)
        {
            if (string.IsNullOrWhiteSpace(room.Number))
                return DataMessages.Required("Número");
            if (room.Number.Length > 50)
                return DataMessages.TooLong("Número", 50);
            if (room.Description is { Length: > 300 })
                return DataMessages.TooLong("Descripción", 300);
            if (room.Features is { Length: > 300 })
                return DataMessages.TooLong("Características", 300);
            return null;
        }

        public async Task<OperationResult<List<Room>>> GetByFloorAsync(int floorId)
        {
            try
            {
                if (floorId <= 0)
                    return OperationResult<List<Room>>.Validation(DataMessages.InvalidId);

                var rooms = await _context.Rooms.AsNoTracking()
                    .Where(r => r.FloorId == floorId)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();
                return OperationResult<List<Room>>.Ok(rooms);
            }
            catch (Exception)
            {
                return OperationResult<List<Room>>.Unexpected(DataMessages.QueryError);
            }
        }

        public async Task<OperationResult<bool>> ExistsNumberInHotelAsync(int hotelId, string number, int? excludeRoomId = null)
        {
            try
            {
                if (hotelId <= 0)
                    return OperationResult<bool>.Validation(DataMessages.InvalidId);
                if (string.IsNullOrWhiteSpace(number))
                    return OperationResult<bool>.Validation(DataMessages.Required("Número"));

                var query = _context.Rooms.Where(r =>
                    r.Floor.Block.HotelId == hotelId && r.Number == number.Trim());

                if (excludeRoomId.HasValue)
                    query = query.Where(r => r.Id != excludeRoomId.Value);

                return OperationResult<bool>.Ok(await query.AnyAsync());
            }
            catch (Exception)
            {
                return OperationResult<bool>.Unexpected(DataMessages.QueryError);
            }
        }

        public async Task<OperationResult<List<Room>>> GetAvailableAsync(int hotelId, DateTime checkIn, DateTime checkOut, int guests)
        {
            try
            {
                if (hotelId <= 0)
                    return OperationResult<List<Room>>.Validation(DataMessages.InvalidId);
                if (checkOut <= checkIn)
                    return OperationResult<List<Room>>.Validation(DataMessages.InvalidDate);
                if (guests <= 0)
                    return OperationResult<List<Room>>.Validation(DataMessages.MustBePositive("Cantidad de huéspedes"));

                var rooms = await _context.Rooms.AsNoTracking()
                    .Include(r => r.RoomType)
                    .Where(r => r.Floor.Block.HotelId == hotelId
                        && r.Floor.IsActive
                        && r.RoomType.Capacity >= guests
                        && r.Status == RoomStatus.Available
                        && !r.Reservations.Any(x =>
                            x.CheckIn < checkOut && x.CheckOut > checkIn
                            && x.Status != ReservationStatus.Cancelled))
                    .ToListAsync();
                return OperationResult<List<Room>>.Ok(rooms);
            }
            catch (Exception)
            {
                return OperationResult<List<Room>>.Unexpected(DataMessages.QueryError);
            }
        }
    }
}
