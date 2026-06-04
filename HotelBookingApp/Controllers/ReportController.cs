using HotelBookingApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {


        private readonly AppDbContext _context;

        public ReportController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
        }

        [HttpGet("bookings/all")]
        public async Task<IActionResult> GetAllBookingsReport()
        {
            var bookings = await _context.Bookings
                .AsNoTracking()
                .Include(b => b.User)
                .Include(b => b.Room)
                .Select(b => new
                {
                    bookingId = b.BookingId,
                    userName = b.User.Name,
                    email = b.User.Email,
                    roomNumber = b.Room.RoomId,
                    roomType = b.Room.RoomType,
                    checkIn = b.CheckInDate,
                    checkOut = b.CheckOutDate,
                    totalDays = EF.Functions.DateDiffDay(b.CheckInDate, b.CheckOutDate),
                    price = b.TotalPrice,
                    roomsBooked = b.NumberOfRooms
                })
                .ToListAsync();

            var summary = new
            {
                totalBookings = bookings.Count,
                totalRoomsBooked = bookings.Sum(b => b.roomsBooked),
                totalRevenue = bookings.Sum(b => b.price)
            };

            return Ok(new
            {
                summary,
                data = bookings
            });
        }
    }

}
