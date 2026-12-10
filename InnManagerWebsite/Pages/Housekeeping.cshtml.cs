using InnManager.Guests;
using InnManager.Hotels;
using InnManager.Housekeeping;
using InnManager.Reservations;
using InnManager.Rooms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class HousekeepingModel : PageModel
    {
        private static HotelSampleData _hotelData { get; set; } = new HotelSampleData();
        public static Hotel hotel = (Hotel)_hotelData.SampleHotel;
        public IEnumerable<HousekeepingTask> Housekeeping { get; set; }
        public void OnGet()
        {
            Housekeeping = (IEnumerable<HousekeepingTask>)hotel.HouseKeepingTasks;
        }
    }
}
