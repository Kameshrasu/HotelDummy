using System.Text.Json.Serialization;

namespace HotelBookingApp.DTOs
{
    public class PaymentVerifyDto
    {
        [JsonPropertyName("razorpay_order_id")]
        public string razorpay_order_id { get; set; }

        [JsonPropertyName("razorpay_payment_id")]
        public string razorpay_payment_id { get; set; }

        [JsonPropertyName("razorpay_signature")]
        public string razorpay_signature { get; set; }
    }
}