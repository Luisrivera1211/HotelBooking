using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Domain.Tests
{
    internal static class Build
    {
        public static readonly DateTime Today = new(2026, 12, 1);

        public static StayPeriod Period(int daysFromToday, int nights) =>
            StayPeriod.Create(Today.AddDays(daysFromToday), Today.AddDays(daysFromToday + nights), Today).Value;

        public static Room NewRoom(int id = 1, RoomStatus status = RoomStatus.Available) =>
            new() { Id = id, Number = "101", Status = status, FloorId = 1, RoomTypeId = 1 };

        public static Floor NewFloor(bool active = true) =>
            new() { Id = 1, Number = 1, IsActive = active };

        public static RoomType NewType(int capacity = 2, decimal rate = 100m) =>
            new() { Id = 1, Name = "Doble", Capacity = capacity, RatePerNight = rate };

        public static Reservation NewReservation(int id, int roomId, int daysFromToday, int nights, bool cancelled = false)
        {
            var reservation = Reservation.Create(roomId, 1, Period(daysFromToday, nights), 2, 100m * nights);
            reservation.Id = id;
            if (cancelled)
                reservation.Cancel();
            return reservation;
        }
    }
}
