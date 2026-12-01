namespace HotelBooking.Application.DTOs.Hotels
{
    public class CreateHotelDto
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Stars { get; set; } = 3;
    }
}
