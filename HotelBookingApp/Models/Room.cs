using System.ComponentModel.DataAnnotations;

namespace HotelBookingApp.Models
{
    public class Room
    {

        [Key]
        public int RoomId { get; set; }
        public int HotelId { get; set; }
        public string RoomType { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int TotalRooms { get; set; }

        public Hotel Hotel { get; set; }
    }

}
