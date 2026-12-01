using HotelBooking.Application.DTOs.Guest;
using HotelBooking.Application.DTOs.Reservation;

namespace HotelBooking.Web.Models
{
    public class GuestDetailsViewModel
    {
        public GuestDto Guest { get; set; } = new();
        public List<ReservationDto> Reservations { get; set; } = new();
    }
}
