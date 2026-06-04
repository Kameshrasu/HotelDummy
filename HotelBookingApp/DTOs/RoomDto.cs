namespace HotelBookingApp.DTOs
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public string RoomType { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }

        public int TotalRooms { get; set; }
    }
}
