namespace HotelBooking.Web.Models
{
    public class RoomsIndexViewModel
    {
        public HotelBooking.Application.DTOs.Floor.FloorDto Floor { get; set; } = null!;
        public List<HotelBooking.Application.DTOs.Room.RoomDto> Rooms { get; set; } = new();
    }
}
