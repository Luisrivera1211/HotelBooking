namespace HotelBooking.Application.DTOs.Room
{
    public class CreateRoomDto
    {
        public int FloorId { get; set; }

        public int RoomTypeId { get; set; }

        public string Number { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Features { get; set; } = string.Empty;
    }
}
