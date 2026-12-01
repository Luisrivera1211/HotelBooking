using HotelBooking.Application.Interfaces;

namespace HotelBooking.Infrastructure.Time
{
    public class SystemClock : IClock
    {
        public DateTime Today => DateTime.Today;
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
