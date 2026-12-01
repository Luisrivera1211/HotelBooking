namespace HotelBooking.Web.Models
{
    public class FloorsIndexViewModel
    {
        public HotelBooking.Application.DTOs.Block.BlockDto Block { get; set; } = null!;
        public List<HotelBooking.Application.DTOs.Floor.FloorDto> Floors { get; set; } = new();
    }
}
