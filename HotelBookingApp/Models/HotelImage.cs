using System.ComponentModel.DataAnnotations;

namespace HotelBookingApp.Models
{
    public class HotelImage
    {

        [Key]
        public int ImageId { get; set; }
        public int HotelId { get; set; }
        public string FileName { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime UploadedAt { get; set; }

        // Navigation
        public Hotel Hotel { get; set; }

    }
}
