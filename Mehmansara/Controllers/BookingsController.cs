
using Mehmansara.Data;
using Mehmansara.Dtos;
using Mehmansara.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mehmansara.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;

            var userIdClaim = User.FindFirst("userId")?.Value;

            return int.TryParse(userIdClaim, out userId);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var isAdmin = User.IsInRole("Admin");

            IQueryable<Booking> query = _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.User);

            if (!isAdmin)
                query = query.Where(b => b.UserId == userId);

            var bookings = await query
                .AsNoTracking()
                .Select(b => new BookingDto(b))
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetById(int id)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var isAdmin = User.IsInRole("Admin");

            var booking = await _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound(new { message = "رزرو پیدا نشد." });

            if (booking.UserId != userId && !isAdmin)
                return Forbid();

            return Ok(new BookingDto(booking));
        }



        [HttpGet("availability/{roomId}")]
        public async Task<ActionResult<IEnumerable<RoomAvailabilityDto>>> GetRoomAvailability(int roomId)
        {
            var roomExists = await _context.Rooms
                .AnyAsync(r => r.Id == roomId);

            if (!roomExists)
                return NotFound(new { message = "اتاق موردنظر پیدا نشد." });

            var bookings = await _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    b.RoomId == roomId &&
                    b.Status != "Cancelled")
                .OrderBy(b => b.CheckInDate)
                .Select(b => new RoomAvailabilityDto
                {
                    RoomId = b.RoomId,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    IsAvailable = false
                })
                .ToListAsync();

            return Ok(bookings);
        }


        [HttpPost]
        public async Task<ActionResult<BookingDto>> Create(
            [FromBody] BookingCreateDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "اطلاعات رزرو معتبر نیست." });

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var room = await _context.Rooms
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            if (room == null)
                return BadRequest(new { message = "اتاق موردنظر پیدا نشد." });

            if (room.Price <= 0)
                return BadRequest(new { message = "قیمت اتاق معتبر نیست." });

            var checkIn = dto.CheckInDate.Date;
            var checkOut = dto.CheckOutDate.Date;
            var today = DateTime.Today;

            if (checkIn < today)
                return BadRequest(new { message = "تاریخ ورود نمی‌تواند در گذشته باشد." });

            if (checkOut <= checkIn)
                return BadRequest(new { message = "تاریخ خروج باید بعد از تاریخ ورود باشد." });

            var hasConflict = await _context.Bookings.AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != "Cancelled" &&
                checkIn < b.CheckOutDate &&
                checkOut > b.CheckInDate
            );

            if (hasConflict)
                return BadRequest(new
                {
                    message = "این اتاق در بازه زمانی انتخاب‌شده قبلاً رزرو شده است."
                });

            var booking = new Booking
            {
                RoomId = dto.RoomId,
                UserId = userId,
                BookingDate = DateTime.UtcNow,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "رزرو با موفقیت ثبت شد.",
                bookingId = booking.Id
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] BookingUpdateDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "اطلاعات ارسالی معتبر نیست." });

            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var isAdmin = User.IsInRole("Admin");

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound(new { message = "رزرو پیدا نشد." });

            if (booking.UserId != userId && !isAdmin)
                return Forbid();

            // وضعیت رزرو از طریق این endpoint قابل تغییر نیست.


            // رزرو پرداخت‌شده قابل ویرایش نیست.
            if (booking.Status == "Paid")
                return BadRequest(new
                {
                    message = "رزرو پرداخت‌شده قابل ویرایش نیست."
                });

            if (booking.Status != "Pending")
                return BadRequest(new
                {
                    message = "این رزرو در وضعیت قابل ویرایش نیست."
                });

            var checkIn = dto.CheckInDate.Date;
            var checkOut = dto.CheckOutDate.Date;

            if (checkIn < DateTime.Today)
                return BadRequest(new { message = "تاریخ ورود نمی‌تواند در گذشته باشد." });

            if (checkOut <= checkIn)
                return BadRequest(new
                {
                    message = "تاریخ خروج باید بعد از تاریخ ورود باشد."
                });

            var hasConflict = await _context.Bookings.AnyAsync(b =>
                b.RoomId == booking.RoomId &&
                b.Id != id &&
                b.Status != "Cancelled" &&
                checkIn < b.CheckOutDate &&
                checkOut > b.CheckInDate
            );

            if (hasConflict)
                return BadRequest(new
                {
                    message = "این اتاق در بازه زمانی جدید تداخل دارد."
                });

            booking.CheckInDate = checkIn;
            booking.CheckOutDate = checkOut;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var isAdmin = User.IsInRole("Admin");

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound(new { message = "رزرو پیدا نشد." });

            if (booking.UserId != userId && !isAdmin)
                return Forbid();

            if (booking.Status != "Pending")
                return BadRequest(new
                {
                    message = "فقط رزروهای در انتظار پرداخت قابل حذف هستند."
                });

            var hasPayment = await _context.Payments
                .AnyAsync(p => p.BookingId == id &&
                    p.Status == "Success");

            if (hasPayment)
                return BadRequest(new
                {
                    message = "رزروی که پرداخت موفق داشته قابل حذف نیست."
                });

            _context.Bookings.Remove(booking);

            await _context.SaveChangesAsync();

            return Ok(new { message = "رزرو با موفقیت حذف شد." });
        }
    }
}
