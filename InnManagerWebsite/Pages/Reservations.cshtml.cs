using InnManager.Guests;
using InnManager.Hotels;
using InnManager.Housekeeping;
using InnManager.Reservations;
using InnManager.Rooms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;

namespace InnManagerWebsite.Pages
{
    public class ReservationsModel : PageModel
    {
        private static HotelSampleData _hotelData { get; set; } = new HotelSampleData();
        public static Hotel hotel = (Hotel)_hotelData.SampleHotel;
        public IEnumerable<Reservation> Reservations { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? SearchTerms { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? reservationStatus { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? Min { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? Max { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? dateTo { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? dateFrom { get; set; }
        public void OnGet()
        {
            Reservations = (IEnumerable<Reservation>)hotel.Reservations;
            Reservations = hotel.SearchReservations(
                SearchTerms,
                reservationStatus,
                Min,
                Max,
                dateTo,
                dateFrom);
        }
    }
}
