using HotelBooking.Application.DTOs.Notification;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Tests.Fakes
{
    internal sealed class InMemoryRoomRepository : InMemoryRepository<Room>, IRoomRepository
    {
        public Task<OperationResult<List<Room>>> GetByFloorAsync(int floorId) =>
            Task.FromResult(OperationResult<List<Room>>.Ok(Store.Values.Where(r => r.FloorId == floorId).ToList()));

        public Task<OperationResult<bool>> ExistsNumberInHotelAsync(int hotelId, string number, int? excludeRoomId = null) =>
            Task.FromResult(OperationResult<bool>.Ok(false));

        public Task<OperationResult<List<Room>>> GetAvailableAsync(int hotelId, DateTime checkIn, DateTime checkOut, int guests) =>
            Task.FromResult(OperationResult<List<Room>>.Ok(new List<Room>()));
    }

    internal sealed class InMemoryFloorRepository : InMemoryRepository<Floor>, IFloorRepository
    {
        public Task<OperationResult<List<Floor>>> GetByBlockIdAsync(int blockId) =>
            Task.FromResult(OperationResult<List<Floor>>.Ok(Store.Values.Where(f => f.BlockId == blockId).ToList()));

        public Task<OperationResult<bool>> ExistsActiveNumberAsync(int blockId, int number, int? excludeFloorId = null) =>
            Task.FromResult(OperationResult<bool>.Ok(false));
    }

    internal sealed class InMemoryGuestRepository : InMemoryRepository<Guest>, IGuestRepository
    {
        public Task<OperationResult<Guest?>> GetByDocumentAsync(string document) =>
            Task.FromResult(OperationResult<Guest?>.Ok(Store.Values.FirstOrDefault(g => g.Document == document)));

        public Task<OperationResult<Guest?>> GetByEmailWithAccountAsync(string email) =>
            Task.FromResult(OperationResult<Guest?>.Ok(Store.Values.FirstOrDefault(g => g.Email == email)));

        public Task<OperationResult<bool>> ExistsDocumentAsync(string document, int? excludeGuestId = null) =>
            Task.FromResult(OperationResult<bool>.Ok(Store.Values.Any(g => g.Document == document && g.Id != excludeGuestId)));
    }

    internal sealed class FakeNotificationService : INotificationService
    {
        public List<NotificationType> Requested { get; } = new();

        public Task<OperationResult<List<NotificationDto>>> NotifyAsync(int reservationId, NotificationType type)
        {
            Requested.Add(type);
            return Task.FromResult(OperationResult<List<NotificationDto>>.Ok(new List<NotificationDto>()));
        }

        public Task<OperationResult<List<NotificationDto>>> GetByReservationAsync(int reservationId) =>
            Task.FromResult(OperationResult<List<NotificationDto>>.Ok(new List<NotificationDto>()));
    }

    internal sealed class FakeClock : IClock
    {
        public FakeClock(DateTime today) { Today = today; }
        public DateTime Today { get; set; }
        public DateTime UtcNow => DateTime.SpecifyKind(Today, DateTimeKind.Utc);
    }
}
