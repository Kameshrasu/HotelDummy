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
    public class AdminHotelController : ControllerBase
    {

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminHotelController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        [HttpPost("hotels")]
        public async Task<IActionResult> AddHotel([FromBody] HotelCreateDto dto)
        {
            var hotel = new Hotel
            {
                Name = dto.Name,
                Location = dto.Location,
                Address = dto.Address,
                Description = dto.Description,
                BasePrice = dto.BasePrice,
                CreatedAt = DateTime.Now
            };

            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();

            return Ok(hotel); 
        }



        [HttpPost("hotel-images")]
        public async Task<IActionResult> UploadImages(
    [FromForm] List<IFormFile> files,
    [FromForm] int hotelId,
    [FromForm] int? primaryIndex // optional
)
        {
            if (files == null || files.Count == 0)
                return BadRequest("No files uploaded");

            var folderPath = Path.Combine(_env.WebRootPath, "images/hotels");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var images = new List<HotelImage>();

            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }


                bool isPrimary = primaryIndex.HasValue && primaryIndex.Value == i;

                images.Add(new HotelImage
                {
                    HotelId = hotelId,
                    FileName = fileName,
                    IsPrimary = isPrimary,
                    UploadedAt = DateTime.Now
                });
            }

            // 🔥 Ensure only ONE primary image
            if (primaryIndex.HasValue)
            {
                var existingPrimary = _context.HotelImages
                    .Where(x => x.HotelId == hotelId && x.IsPrimary)
                    .ToList();

                foreach (var img in existingPrimary)
                    img.IsPrimary = false;
            }

            _context.HotelImages.AddRange(images);
            await _context.SaveChangesAsync();

            return Ok(images);
        }




        [HttpPost("rooms")]
        public async Task<IActionResult> AddRoom([FromBody] RoomCreateDto dto)
        {
            // 🔍 Check hotel exists
            var hotelExists = await _context.Hotels.AnyAsync(h => h.HotelId == dto.HotelId);


            if (!hotelExists)
                return BadRequest("Invalid HotelId");

            var room = new Room
            {
                HotelId = dto.HotelId,
                RoomType = dto.RoomType,
                Price = dto.Price,
                Capacity = dto.Capacity,
                TotalRooms = dto.TotalRooms
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return Ok(room);
        }













    }







}