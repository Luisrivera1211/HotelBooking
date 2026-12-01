using HotelBooking.Domain.Common;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Rules;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Services
{
    public static class BookingPolicy
    {
        public static Result ValidateGuestCount(int guestCount) =>
            guestCount > 0
                ? Result.Ok()
                : Result.Validation(BookingMessages.GuestCountMustBePositive);

        public static Result<decimal> Evaluate(
            Room room,
            Floor floor,
            RoomType roomType,
            StayPeriod period,
            int guestCount,
            IEnumerable<Reservation> existingReservations,
            int? excludeReservationId = null)
        {
            if (!room.IsAvailableForBooking)
                return Result<decimal>.Conflict(BookingMessages.RoomStatusNotAvailable);

            if (!floor.IsActive)
                return Result<decimal>.Conflict(BookingMessages.FloorInactive);

            if (!roomType.Accepts(guestCount))
                return Result<decimal>.Validation(BookingMessages.GuestCapacityExceeded);

            var overlaps = existingReservations.Any(r =>
                r.RoomId == room.Id
                && (excludeReservationId is null || r.Id != excludeReservationId.Value)
                && r.Status != ReservationStatus.Cancelled
                && period.Overlaps(r.CheckIn, r.CheckOut));

            if (overlaps)
                return Result<decimal>.Conflict(BookingMessages.RoomNotAvailable);

            return Result<decimal>.Ok(roomType.PriceFor(period.Nights));
        }
    }
}
