namespace HotelBookingApp.DTOs
{
    public class BookingCreateDto
    {
        public int UserId { get; set; }
        public int HotelId { get; set; }
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int totalrooms { get; set; }
    }

}
