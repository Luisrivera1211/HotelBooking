using HotelBooking.Domain.Common;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.Rules;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Entities
{
    public sealed class Reservation : AuditEntity, IAuditable
    {
        private Reservation() { }   

        public DateTime CheckIn { get; private set; }
        public DateTime CheckOut { get; private set; }
        public int GuestCount { get; private set; }
        public decimal Total { get; private set; }
        public ReservationStatus Status { get; private set; }
        public int RoomId { get; private set; }
        public int GuestId { get; private set; }
        public Room Room { get; private set; } = null!;
        public Guest Guest { get; private set; } = null!;
        public List<Notification> Notifications { get; private set; } = new();

        public static Reservation Create(int roomId, int guestId, StayPeriod period, int guestCount, decimal total) =>
            new()
            {
                RoomId = roomId,
                GuestId = guestId,
                CheckIn = period.CheckIn,
                CheckOut = period.CheckOut,
                GuestCount = guestCount,
                Total = total,
                Status = ReservationStatus.Pending
            };

        public Result EnsureModifiable() =>
            (Status is ReservationStatus.Pending or ReservationStatus.Confirmed)
                ? Result.Ok()
                : Result.Conflict(BookingMessages.ReservationNotModifiable);

        public Result<bool> Reschedule(int roomId, StayPeriod period, int guestCount, decimal total)
        {
            var modifiable = EnsureModifiable();
            if (!modifiable.Success)
                return Result<bool>.Fail(modifiable.Error!);

            var significant = RoomId != roomId || CheckIn != period.CheckIn || CheckOut != period.CheckOut;

            RoomId = roomId;
            CheckIn = period.CheckIn;
            CheckOut = period.CheckOut;
            GuestCount = guestCount;
            Total = total;

            return Result<bool>.Ok(significant);
        }

        public Result Confirm()
        {
            if (Status != ReservationStatus.Pending)
                return Result.Conflict(BookingMessages.ReservationNotConfirmable);

            Status = ReservationStatus.Confirmed;
            return Result.Ok();
        }

        public Result Cancel()
        {
            if (Status is not (ReservationStatus.Pending or ReservationStatus.Confirmed))
                return Result.Conflict(BookingMessages.ReservationNotCancellable);

            Status = ReservationStatus.Cancelled;
            return Result.Ok();
        }
    }
}
