namespace HotelBookingApp.DTOs
{
    public class HotelDetailsDto
    {
        public int HotelId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }

        public List<string> Images { get; set; }
        public List<RoomDto> Rooms { get; set; }
        public List<ReviewDto> Reviews { get; set; }
    }

}
 