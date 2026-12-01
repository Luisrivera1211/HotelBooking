namespace HotelBooking.Web.Models
{
    public class BlocksIndexViewModel
    {
        public HotelBooking.Application.DTOs.Hotels.HotelDto Hotel { get; set; } = null!;
        public List<HotelBooking.Application.DTOs.Block.BlockDto> Blocks { get; set; } = new();
    }
}
