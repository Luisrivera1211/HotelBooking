using HotelBooking.Application.DTOs.Availability;
using HotelBooking.Application.DTOs.Room;
using HotelBooking.Application.Results;

namespace HotelBooking.Application.Interfaces
{
    public interface IAvailabilityService
    {
        Task<OperationResult<List<RoomDto>>> SearchAsync(AvailabilitySearchDto dto);
    }
}
