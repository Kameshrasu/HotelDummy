using HotelBookingApp.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;

namespace HotelBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {


        private readonly string key = "rzp_test_SddegpHhhSbr3x";
        private readonly string secret = "aZkXnRrZnrOC3kKc7daEWphV";

        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] int amount)
        {
            RazorpayClient client = new RazorpayClient(key, secret);

            var options = new Dictionary<string, object>
        {
            { "amount", amount * 100 }, // paise
            { "currency", "INR" },
            { "receipt", Guid.NewGuid().ToString() }
        };

            var order = client.Order.Create(options);

            return Ok(new
            {
                id = order["id"].ToString(),
                amount = Convert.ToInt32(order["amount"]),
                currency = order["currency"].ToString()
            });
        }

        [HttpPost("verify")]
        public IActionResult Verify([FromBody] PaymentVerifyDto data)
        {
            return Ok("Temporarily bypassed verification");
        }
    }

}
