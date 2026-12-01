using HotelBooking.Application.DTOs.Availability;
using HotelBooking.Application.DTOs.Room;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Mappers;
using HotelBooking.Application.Results;
using HotelBooking.Domain.Services;
using HotelBooking.Domain.ValueObjects;

namespace HotelBooking.Application.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IHotelRepository _hotelRepository;
        private readonly IClock _clock;

        public AvailabilityService(IRoomRepository roomRepository, IHotelRepository hotelRepository, IClock clock)
        {
            _roomRepository = roomRepository;
            _hotelRepository = hotelRepository;
            _clock = clock;
        }

        public async Task<OperationResult<List<RoomDto>>> SearchAsync(AvailabilitySearchDto dto)
        {
            if (dto is null)
                return OperationResult<List<RoomDto>>.Validation(DataMessages.EntityRequired);

            var period = StayPeriod.Create(dto.CheckIn, dto.CheckOut, _clock.Today);
            if (!period.Success)
                return OperationResult<List<RoomDto>>.Fail(period.Error!.Message, period.Error.Type);

            var guests = BookingPolicy.ValidateGuestCount(dto.GuestCount);
            if (!guests.Success)
                return OperationResult<List<RoomDto>>.Fail(guests.Error!.Message, guests.Error.Type);

            var hotel = await _hotelRepository.GetEntityByIdAsync(dto.HotelId);
            if (!hotel.Success)
                return OperationResult<List<RoomDto>>.Fail(hotel.Message, hotel.ErrorType);

            if (!hotel.Data!.IsActive)
                return OperationResult<List<RoomDto>>.Conflict(ErrorMessages.HotelInactive);

            var rooms = await _roomRepository.GetAvailableAsync(
                dto.HotelId, period.Value.CheckIn, period.Value.CheckOut, dto.GuestCount);
            if (!rooms.Success)
                return OperationResult<List<RoomDto>>.Fail(rooms.Message, rooms.ErrorType);

            var list = rooms.Data!.Select(r => RoomMapper.ToDto(r, r.RoomType)).ToList();

            return OperationResult<List<RoomDto>>.Ok(list, list.Count == 0 ? ErrorMessages.NoRoomsAvailable : string.Empty);
        }
    }
}
