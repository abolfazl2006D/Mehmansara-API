using Mehmansara.Data;
using Mehmansara.Dtos;
using Mehmansara.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
namespace Mehmansara.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]  // 🔐 کل کنترلر نیاز به لاگین دارد
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]  // 🔐 فقط ادمین میتونه لیست کاربران رو ببینه
        public IActionResult GetAll()
        {
            var users = _context.Users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.Name,
                LastName = u.LastName,
                PhoneNumber = u.PhoneNumber,
                IsAdmin = u.IsAdmin
            }).ToList();

            return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]  // 🔐 فقط ادمین میتونه کاربر خاصی رو ببینه
        public IActionResult GetById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound(new { message = "کاربر پیدا نشد." });

            return Ok(new UserDto
            {
                Id = user.Id,
                FirstName = user.Name,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                IsAdmin = user.IsAdmin
            });
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var phoneExists = await _context.Users
                .AnyAsync(u => u.PhoneNumber == dto.PhoneNumber);

            if (phoneExists)
                return Conflict(new
                {
                    message = "کاربر با این شماره تلفن قبلاً ثبت نام کرده است."
                });

            var user = new User
            {
                Name = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsAdmin = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "ثبت‌نام با موفقیت انجام شد."
            });
        }

        [HttpPut("{id}")]
        [Authorize]  // 🔐 فقط خود کاربر یا ادمین میتونه ویرایش کنه
        public IActionResult Update(int id, [FromBody] UserUpdateDto dto)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized(new { message = "کاربر شناسایی نشد." });

            var currentUserId = int.Parse(userIdClaim);
            var isAdmin = User.IsInRole("Admin");

            // فقط خود کاربر یا ادمین میتونه ویرایش کنه
            if (currentUserId != id && !isAdmin)
                return Forbid("شما اجازه ویرایش این کاربر را ندارید.");

            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound(new { message = "کاربر پیدا نشد." });

            if (user.PhoneNumber != dto.PhoneNumber &&
                _context.Users.Any(u => u.PhoneNumber == dto.PhoneNumber && u.Id != id))
                return Conflict(new { message = "این شماره تلفن توسط کاربر دیگری استفاده شده است." });

            user.Name = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;

            _context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]  // 🔐 فقط ادمین میتونه حذف کنه
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound(new { message = "کاربر پیدا نشد." });

            // جلوگیری از حذف ادمین اصلی (اختیاری)
            if (user.IsAdmin && id == 1)
                return BadRequest(new { message = "حذف ادمین اصلی امکان پذیر نیست." });

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { message = "کاربر با موفقیت حذف شد." });
        }

        [HttpPost("check")]
        [AllowAnonymous]  // ✅ چک کردن کاربر نیازی به لاگین ندارد
        public IActionResult CheckUserAndProceed([FromBody] PhoneNumberDto dto)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.PhoneNumber == dto.PhoneNumber);

            if (existingUser != null)
            {
                return Ok(new
                {
                    status = "UserExists",
                    userId = existingUser.Id
                });
            }

            return Ok(new
            {
                status = "NeedsRegistration",
                userId = (int?)null
            });
        }
    }
}

