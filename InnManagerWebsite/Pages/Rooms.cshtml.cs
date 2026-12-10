using InnManager.Enums;
using InnManager.Guests;
using InnManager.Hotels;
using InnManager.Housekeeping;
using InnManager.Reservations;
using InnManager.Rooms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnManagerWebsite.Pages
{
    public class RoomsModel : PageModel
    {
        private static HotelSampleData _hotelData { get; set; } = new HotelSampleData();
        public static Hotel hotel = (Hotel)_hotelData.SampleHotel;
        public IEnumerable<Room> Rooms { get; set; }
        [BindProperty(SupportsGet = true)]
        public string SearchTerms { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? Min { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? Max { get; set; }
        [BindProperty(SupportsGet = true)]

        public string? roomType { get; set; }

        [BindProperty(SupportsGet = true)]

        public string? Availability { get; set; }
        public void OnGet()
        {
            string? SearchTerms = Request.Query["SearchTerms"];
            string? roomType = Request.Query["roomType"];
            string? Availability = Request.Query["Availability"];
            Rooms = hotel.SearchRooms(SearchTerms, roomType, Availability, Min, Max);
        }
    }
}
