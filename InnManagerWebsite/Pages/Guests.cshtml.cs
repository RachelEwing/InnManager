using InnManager.Guests;
using InnManager.Hotels;
using InnManager.Housekeeping;
using InnManager.Reservations;
using InnManager.Rooms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class GuestsModel : PageModel
    {
        private static HotelSampleData _hotelData { get; set; } = new HotelSampleData();
        public static Hotel hotel = (Hotel)_hotelData.SampleHotel;
        public IEnumerable<Guest> Guests { get; set; }
        public void OnGet()
        {
            Guests = (IEnumerable<Guest>)hotel.Guests;
        }
    }
}
