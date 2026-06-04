using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace HotelBookingApp.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<HotelImage> Images { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }

}
