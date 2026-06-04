namespace HotelBookingApp.DTOs
{
    public class CheckAvailabilityDto
    {

        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int RoomsRequested { get; set; }

}

}
