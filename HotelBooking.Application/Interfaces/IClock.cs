namespace HotelBooking.Application.Interfaces
{
    public interface IClock
    {
        DateTime Today { get; }
        DateTime UtcNow { get; }
    }
}
