using HotelBooking.Application.Services;
using HotelBooking.Application.Tests.Fakes;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

namespace HotelBooking.Application.Tests
{
    internal sealed class BookingFixture
    {
        public static readonly DateTime Today = new(2026, 12, 1);

        public InMemoryReservationRepository Reservations { get; } = new();
        public InMemoryRoomRepository Rooms { get; } = new();
        public InMemoryFloorRepository Floors { get; } = new();
        public InMemoryGuestRepository Guests { get; } = new();
        public InMemoryRepository<RoomType> RoomTypes { get; } = new();
        public FakeNotificationService Notifications { get; } = new();
        public FakeClock Clock { get; } = new(Today);
        public ReservationService Service { get; }

        public BookingFixture(RoomStatus roomStatus = RoomStatus.Available, bool floorActive = true, int capacity = 2, decimal rate = 100m)
        {
            RoomTypes.Seed(new RoomType { Id = 1, Name = "Doble", Capacity = capacity, RatePerNight = rate });
            Floors.Seed(new Floor { Id = 1, Number = 1, IsActive = floorActive });
            Rooms.Seed(new Room { Id = 1, Number = "101", Status = roomStatus, FloorId = 1, RoomTypeId = 1 });
            Guests.Seed(new Guest { Id = 1, FullName = "Ana Pérez", Document = "001-0000000-1", Email = "ana@test.com", Phone = "809-555-0000" });

            Reservations.RoomLookup = id => Rooms.Find(id);
            Reservations.GuestLookup = id => Guests.Find(id);

            Service = new ReservationService(Reservations, Rooms, Floors, Guests, RoomTypes, Notifications, Clock);
        }
    }
}
