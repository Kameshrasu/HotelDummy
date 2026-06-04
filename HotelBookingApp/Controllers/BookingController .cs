using HotelBookingApp.Data;
using HotelBookingApp.DTOs;
using HotelBookingApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace HotelBookingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {

        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto dto)
        {
            // 🔍 Validate User
            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId);
            if (!userExists)
                return BadRequest("Invalid UserId");

            // 🔍 Validate Hotel
            var hotelExists = await _context.Hotels.AnyAsync(h => h.HotelId == dto.HotelId);
            if (!hotelExists)
                return BadRequest("Invalid HotelId");

            // 🔍 Validate Room
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r => r.RoomId == dto.RoomId && r.HotelId == dto.HotelId);

            if (room == null)
                return BadRequest("Invalid Room for this Hotel");

            // 💰 Calculate total price
            var totalDays = (dto.CheckOutDate - dto.CheckInDate).Days;

            if (totalDays <= 0)
                return BadRequest("Invalid date range");

            var totalPrice = totalDays * room.Price * dto.totalrooms;

            var booking = new Booking
            {
                UserId = dto.UserId,
                HotelId = dto.HotelId,
                RoomId = dto.RoomId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                NumberOfRooms = dto.totalrooms,
                TotalPrice = totalPrice,

                Status = "Confirmed"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(booking);
        }


        [HttpPost("check-availability")]
        public IActionResult CheckAvailability([FromBody] CheckAvailabilityDto dto)
        {
            // 🔒 1. Basic validation
            if (dto.CheckIn >= dto.CheckOut)
                return BadRequest("Invalid date range");

            if (dto.RoomsRequested <= 0)
                return BadRequest("Invalid number of rooms");

            // 🛏️ 2. Get room details
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == dto.RoomId);

            if (room == null)
                return NotFound("Room not found");

            // 📅 3. Get overlapping bookings
            // Inside CheckAvailability method
            var bookedRooms = _context.Bookings
                .Where(b => b.RoomId == dto.RoomId &&
                            b.Status.ToLower() == "confirmed" && // Force lowercase for both
                            b.CheckInDate < dto.CheckOut &&
                            b.CheckOutDate > dto.CheckIn)
                .Select(b => (int?)b.NumberOfRooms)
                .Sum() ?? 0;

            // 🧮 4. Calculate availability
            int availableRooms = room.TotalRooms - bookedRooms;

            bool isAvailable = availableRooms >= dto.RoomsRequested;

            // 📤 5. Return response
            return Ok(new
            {
                isAvailable,
                availableRooms
            });
        }

        [HttpGet("unavailable-dates/{roomId}")]
        public IActionResult GetUnavailableDates(int roomId)
        {
            var bookings = _context.Bookings
                .Where(b => b.RoomId == roomId && b.Status == "CONFIRMED")
                .ToList();

            var unavailableDates = new List<DateTime>();

            foreach (var booking in bookings)
            {
                for (var date = booking.CheckInDate; date < booking.CheckOutDate; date = date.AddDays(1))
                {
                    unavailableDates.Add(date);
                }
            }

            return Ok(unavailableDates);
        }


        [HttpGet("availability-calendar")]
        public async Task<IActionResult> GetAvailabilityCalendar(int roomId, DateTime start, DateTime end)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null) return NotFound();

            // Get all confirmed bookings for this room in the date range
            var bookings = await _context.Bookings
                .Where(b => b.RoomId == roomId && b.Status == "Confirmed" &&
                            b.CheckInDate < end && b.CheckOutDate > start)
                .ToListAsync();

            var calendar = new List<object>();

            for (var date = start.Date; date < end.Date; date = date.AddDays(1))
            {
                // Calculate rooms used on THIS specific day
                var roomsOccupied = bookings
                    .Where(b => date >= b.CheckInDate && date < b.CheckOutDate)
                    .Sum(b => b.NumberOfRooms); // Ensure you have NumberOfRooms in your model

                calendar.Add(new
                {
                    Date = date,
                    AvailableCount = room.TotalRooms - roomsOccupied
                });
            }

            return Ok(calendar);
        }

    }
}
