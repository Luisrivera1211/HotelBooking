using HotelBooking.Application.DTOs.Hotels;
using HotelBooking.Application.DTOs.Room;

namespace HotelBooking.Web.Models
{
    public class AvailabilityViewModel
    {
        public AvailabilitySearchViewModel Search { get; set; } = new();
        public List<HotelDto> Hotels { get; set; } = new();
        public List<RoomDto>? Rooms { get; set; }
    }
}
