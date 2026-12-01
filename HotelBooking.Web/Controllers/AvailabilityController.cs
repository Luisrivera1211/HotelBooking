using HotelBooking.Application.DTOs.Availability;
using HotelBooking.Application.Interfaces;
using HotelBooking.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Web.Controllers
{
    [AllowAnonymous]
    public class AvailabilityController : AppController
    {
        private readonly IAvailabilityService _availabilityService;
        private readonly IHotelService _hotelService;

        public AvailabilityController(IAvailabilityService availabilityService, IHotelService hotelService)
        {
            _availabilityService = availabilityService;
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? hotelId)
        {
            var search = new AvailabilitySearchViewModel
            {
                HotelId = hotelId ?? 0,
                CheckIn = DateTime.Today,
                CheckOut = DateTime.Today.AddDays(1),
                GuestCount = 1
            };
            return await BuildView(search, rooms: null);
        }

        [HttpPost]
        public async Task<IActionResult> Index([Bind(Prefix = nameof(AvailabilityViewModel.Search))] AvailabilitySearchViewModel search)
        {
            if (!ModelState.IsValid)
                return await BuildView(search, rooms: null);

            var result = await _availabilityService.SearchAsync(search.ToDto());
            if (!result.Success)
            {
                AddError(result);
                return await BuildView(search, rooms: null);
            }

            return await BuildView(search, result.Data);
        }

        private async Task<IActionResult> BuildView(AvailabilitySearchViewModel search, List<HotelBooking.Application.DTOs.Room.RoomDto>? rooms)
        {
            var hotels = await _hotelService.GetAllAsync();
            if (!hotels.Success)
                ShowError(hotels.Message);

            return View(new AvailabilityViewModel
            {
                Search = search,
                Hotels = hotels.Success ? hotels.Data!.Where(h => h.IsActive).ToList() : new(),
                Rooms = rooms
            });
        }
    }
}
