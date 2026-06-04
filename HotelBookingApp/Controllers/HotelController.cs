using HotelBookingApp.Data;
using HotelBookingApp.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {


        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HotelController(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetHotels()
        {
            var request = _httpContextAccessor.HttpContext.Request;

            var baseUrl = $"{request.Scheme}://{request.Host}";

            var hotels = await _context.Hotels
                .Select(h => new HotelCardDto
                {
                    HotelId = h.HotelId,
                    Name = h.Name,
                    Location = h.Location,
                    Price = h.BasePrice,
                    Rating = h.Rating,

                    ImageUrl = h.Images
                        .Where(img => img.IsPrimary)
                        .Select(img => baseUrl + "/images/hotels/" + img.FileName)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHotelDetails(int id)
        {
            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";

            var hotel = await _context.Hotels
                .Where(h => h.HotelId == id)
                .Select(h => new HotelDetailsDto
                {
                    HotelId = h.HotelId,
                    Name = h.Name,
                    Location = h.Location,
                    Address = h.Address,
                    Description = h.Description,
                    Rating = h.Rating,

                    // ✅ ALL IMAGES
                    Images = h.Images
                        .Select(img => baseUrl + "/images/hotels/" + img.FileName)
                        .ToList(),

                    // ✅ ROOMS
                    Rooms = h.Rooms
                        .Select(r => new RoomDto
                        {
                            RoomId = r.RoomId,
                            RoomType = r.RoomType,
                            Price = r.Price,
                            Capacity = r.Capacity,
                            TotalRooms = r.TotalRooms
                        })
                        .ToList(),

                    // ✅ REVIEWS
                    Reviews = h.Reviews
                        .Select(r => new ReviewDto
                        {
                            UserName = r.User.Name,
                            Rating = r.Rating,
                            Comment = r.Comment
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (hotel == null)
                return NotFound("Hotel not found");

            return Ok(hotel);
        }

    }
}
