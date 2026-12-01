using HotelBooking.Domain.Common;

namespace HotelBooking.Domain.Entities
{
    public sealed class RoomType : AuditEntity
    {

        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal RatePerNight { get; set; }

        public List<Room> Rooms { get; set; } = new();

        public bool Accepts(int guests) => guests <= Capacity;

        public decimal PriceFor(int nights) => nights * RatePerNight;

    }
}
