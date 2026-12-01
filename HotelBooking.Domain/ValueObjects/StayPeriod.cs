using HotelBooking.Domain.Common;
using HotelBooking.Domain.Rules;

namespace HotelBooking.Domain.ValueObjects
{
    public readonly record struct StayPeriod
    {
        private StayPeriod(DateTime checkIn, DateTime checkOut)
        {
            CheckIn = checkIn;
            CheckOut = checkOut;
        }

        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public int Nights => (CheckOut - CheckIn).Days;

        public static Result<StayPeriod> Create(DateTime checkIn, DateTime checkOut, DateTime today)
        {
            var from = checkIn.Date;
            var to = checkOut.Date;

            if (to <= from)
                return Result<StayPeriod>.Validation(BookingMessages.InvalidDates);
            if (from < today.Date)
                return Result<StayPeriod>.Validation(BookingMessages.PastDates);

            return Result<StayPeriod>.Ok(new StayPeriod(from, to));
        }

        public bool Overlaps(DateTime otherCheckIn, DateTime otherCheckOut) =>
            CheckIn < otherCheckOut && CheckOut > otherCheckIn;
    }
}
