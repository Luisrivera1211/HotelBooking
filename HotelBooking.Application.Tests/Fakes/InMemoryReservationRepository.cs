using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Tests.Fakes
{
    internal class InMemoryReservationRepository : InMemoryRepository<Reservation>, IReservationRepository
    {
        public Func<int, Room?> RoomLookup { get; set; } = _ => null;
        public Func<int, Guest?> GuestLookup { get; set; } = _ => null;

        public Task<OperationResult<List<Reservation>>> GetOverlappingAsync(
            int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId = null)
        {
            var list = Store.Values
                .Where(r => r.RoomId == roomId
                            && r.CheckIn < checkOut
                            && r.CheckOut > checkIn
                            && r.Status != ReservationStatus.Cancelled
                            && (excludeReservationId is null || r.Id != excludeReservationId.Value))
                .ToList();

            return Task.FromResult(OperationResult<List<Reservation>>.Ok(list));
        }

        public Task<OperationResult<List<Reservation>>> GetByGuestAsync(int guestId) =>
            Task.FromResult(OperationResult<List<Reservation>>.Ok(Store.Values.Where(r => r.GuestId == guestId).ToList()));

        public Task<OperationResult<Reservation?>> GetWithDetailsAsync(int id)
        {
            if (!Store.TryGetValue(id, out var reservation))
                return Task.FromResult(OperationResult<Reservation?>.NotFound(DataMessages.NotFound));

            SetNavigation(reservation, nameof(Reservation.Room), RoomLookup(reservation.RoomId));
            SetNavigation(reservation, nameof(Reservation.Guest), GuestLookup(reservation.GuestId));
            return Task.FromResult(OperationResult<Reservation?>.Ok(reservation));
        }

        private static void SetNavigation(Reservation reservation, string property, object? value) =>
typeof(Reservation).GetProperty(property)!.SetValue(reservation, value);
    }
}
