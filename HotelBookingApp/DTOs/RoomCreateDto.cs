namespace HotelBookingApp.DTOs
{
    public class RoomCreateDto
    {
        public int HotelId { get; set; }
        public string RoomType { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int TotalRooms { get; set; }
    }
}
