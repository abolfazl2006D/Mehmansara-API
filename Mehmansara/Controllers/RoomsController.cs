
using Mehmansara.Data;
using Mehmansara.Dtos;
using Mehmansara.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text.Json;

namespace Mehmansara.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private const long MaxImageSize = 5 * 1024 * 1024;

        private readonly ILogger<RoomsController> _logger;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public RoomsController(
            AppDbContext context,
            IWebHostEnvironment env,
            ILogger<RoomsController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // ==========================
        // Image Helpers
        // ==========================

        private string GetImageFolder()
        {
            var webRoot = _env.WebRootPath ??
                Path.Combine(_env.ContentRootPath, "wwwroot");

            var folder = Path.Combine(webRoot, "room-images");

            Directory.CreateDirectory(folder);

            return folder;
        }

        private static bool IsValidImage(byte[] header, string extension)
        {
            if (extension == ".jpg" || extension == ".jpeg")
            {
                return header.Length >= 3 &&
                       header[0] == 0xFF &&
                       header[1] == 0xD8 &&
                       header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return header.Length >= 8 &&
                       header[0] == 0x89 &&
                       header[1] == 0x50 &&
                       header[2] == 0x4E &&
                       header[3] == 0x47 &&
                       header[4] == 0x0D &&
                       header[5] == 0x0A &&
                       header[6] == 0x1A &&
                       header[7] == 0x0A;
            }

            if (extension == ".gif")
            {
                return header.Length >= 6 &&
                       header[0] == 0x47 &&
                       header[1] == 0x49 &&
                       header[2] == 0x46 &&
                       header[3] == 0x38;
            }

            if (extension == ".webp")
            {
                return header.Length >= 12 &&
                       header[0] == 0x52 &&
                       header[1] == 0x49 &&
                       header[2] == 0x46 &&
                       header[3] == 0x46 &&
                       header[8] == 0x57 &&
                       header[9] == 0x45 &&
                       header[10] == 0x42 &&
                       header[11] == 0x50;
            }

            return false;
        }

        private async Task<List<string>> SaveRoomImagesAsync(
            IFormFile[]? images)
        {
            var result = new List<string>();

            if (images == null || images.Length == 0)
                return result;

            if (images.Length > 10)
                throw new InvalidOperationException(
                    "حداکثر ۱۰ تصویر قابل آپلود است.");

            var folder = GetImageFolder();

            var allowedExtensions = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                ".jpg", ".jpeg", ".png", ".webp", ".gif"
            };

            try
            {
                foreach (var file in images)
                {
                    if (file == null || file.Length == 0)
                        continue;

                    if (file.Length > MaxImageSize)
                        throw new InvalidOperationException(
                            "حجم هر تصویر نباید بیشتر از ۵ مگابایت باشد.");

                    var extension = Path.GetExtension(file.FileName);

                    if (string.IsNullOrWhiteSpace(extension) ||
                        !allowedExtensions.Contains(extension))
                    {
                        throw new InvalidOperationException(
                            "فرمت تصویر مجاز نیست.");
                    }

                    byte[] header = new byte[12];

                    await using (var input = file.OpenReadStream())
                    {
                        var bytesRead = await input.ReadAsync(
                            header, 0, header.Length);

                        if (!IsValidImage(
                            header.Take(bytesRead).ToArray(),
                            extension.ToLowerInvariant()))
                        {
                            throw new InvalidOperationException(
                                "محتوای فایل با فرمت تصویر مطابقت ندارد.");
                        }
                    }

                    var fileName =
                        $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";

                    var fullPath = Path.Combine(folder, fileName);

                    await using (var stream = new FileStream(
                        fullPath,
                        FileMode.CreateNew,
                        FileAccess.Write))
                    {
                        await file.CopyToAsync(stream);
                    }

                    result.Add($"/room-images/{fileName}");
                }

                return result;
            }
            catch
            {
                DeleteImageFiles(result);
                throw;
            }
        }

        private void DeleteImageFiles(IEnumerable<string> imagePaths)
        {
            var folder = GetImageFolder();

            foreach (var imagePath in imagePaths)
            {
                var fileName = Path.GetFileName(imagePath);
                var fullPath = Path.Combine(folder, fileName);

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }
        }

        private List<string> GetImagePaths(string? imagesJson)
        {
            if (string.IsNullOrWhiteSpace(imagesJson))
                return new List<string>();

            try
            {
                return JsonSerializer.Deserialize<List<string>>(imagesJson)
                    ?? new List<string>();
            }
            catch (JsonException)
            {
                return new List<string>();
            }
        }

        // ==========================
        // Public Endpoints
        // ==========================

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<RoomDtos>>> GetAll()
        {
            var rooms = await _context.Rooms
                .AsNoTracking()
                .Include(r => r.RoomComments)
                    .ThenInclude(c => c.User)
                .ToListAsync();

            var result = rooms
                .Select(r => new RoomDtos(r))
                .ToList();

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<RoomDtos>> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "شناسه اتاق معتبر نیست."
                });

            var room = await _context.Rooms
                .AsNoTracking()
                .Include(r => r.RoomComments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound(new
                {
                    message = "اتاق موردنظر پیدا نشد."
                });

            return Ok(new RoomDtos(room));
        }

        [HttpGet("{roomId:int}/comments")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<RoomCommentDto>>> GetComments(
            int roomId)
        {
            if (roomId <= 0)
                return BadRequest(new
                {
                    message = "شناسه اتاق معتبر نیست."
                });

            var roomExists = await _context.Rooms
                .AnyAsync(r => r.Id == roomId);

            if (!roomExists)
                return NotFound(new
                {
                    message = "اتاق موردنظر پیدا نشد."
                });

            var comments = await _context.RoomComments
                .AsNoTracking()
                .Where(c => c.RoomId == roomId && c.IsConfirmed)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new RoomCommentDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserFullName = c.User == null
                        ? string.Empty
                        : $"{c.User.Name} {c.User.LastName}",
                    CommentText = c.CommentText,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(comments);
        }

        // ==========================
        // Admin Only - Create Room
        // ==========================

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(55 * 1024 * 1024)]
        public async Task<ActionResult<RoomDtos>> Create(
            [FromForm] RoomCreateDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Info))
            {
                return BadRequest(new
                {
                    message = "نام و توضیحات اتاق الزامی هستند."
                });
            }

            if (dto.Price <= 0 || dto.Price > 1000000000)
                return BadRequest(new
                {
                    message = "قیمت اتاق معتبر نیست."
                });

            List<string> imagePaths;

            try
            {
                imagePaths = await SaveRoomImagesAsync(dto.Images);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

            var room = new Room
            {
                Name = dto.Name.Trim(),
                Info = dto.Info.Trim(),
                Price = dto.Price,
                IsReserved = dto.IsReserved,
                Images = JsonSerializer.Serialize(imagePaths)
            };

            try
            {
                _context.Rooms.Add(room);

                await _context.SaveChangesAsync();

                var createdRoom = await _context.Rooms
                    .AsNoTracking()
                    .Include(r => r.RoomComments)
                        .ThenInclude(c => c.User)
                    .FirstOrDefaultAsync(r => r.Id == room.Id);

                if (createdRoom == null)
                {
                    throw new InvalidOperationException(
                        "اتاق ایجاد شد اما دریافت اطلاعات آن ناموفق بود.");
                }

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = room.Id },
                    new RoomDtos(createdRoom));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating room");

                DeleteImageFiles(imagePaths);

                throw;
            }
        }

        // ==========================
        // Admin Only - Update Room
        // ==========================

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(55 * 1024 * 1024)]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] RoomUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "شناسه اتاق معتبر نیست."
                });

            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Info))
            {
                return BadRequest(new
                {
                    message = "نام و توضیحات اتاق الزامی هستند."
                });
            }

            if (dto.Price <= 0 || dto.Price > 1000000000)
                return BadRequest(new
                {
                    message = "قیمت اتاق معتبر نیست."
                });

            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound(new
                {
                    message = "اتاق موردنظر پیدا نشد."
                });

            var oldImages = GetImagePaths(room.Images);
            var newImages = new List<string>();

            if (dto.Images != null && dto.Images.Length > 0)
            {
                try
                {
                    newImages = await SaveRoomImagesAsync(dto.Images);
                }
                catch (InvalidOperationException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            room.Name = dto.Name.Trim();
            room.Info = dto.Info.Trim();
            room.Price = dto.Price;
            room.IsReserved = dto.IsReserved;

            if (newImages.Count > 0)
                room.Images = JsonSerializer.Serialize(newImages);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating room {RoomId}",
                    id);

                DeleteImageFiles(newImages);

                throw;
            }

            if (newImages.Count > 0)
                DeleteImageFiles(oldImages);

            return NoContent();
        }

        // ==========================
        // Admin Only - Delete Room
        // ==========================

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "شناسه اتاق معتبر نیست."
                });

            var room = await _context.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound(new
                {
                    message = "اتاق موردنظر پیدا نشد."
                });

            if (room.Bookings != null && room.Bookings.Any())
            {
                return BadRequest(new
                {
                    message = "اتاق دارای سابقه رزرو است و قابل حذف نیست."
                });
            }

            var imagePaths = GetImagePaths(room.Images);

            try
            {
                _context.Rooms.Remove(room);

                await _context.SaveChangesAsync();

                DeleteImageFiles(imagePaths);

                return Ok(new
                {
                    message = "اتاق با موفقیت حذف شد."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting room {RoomId}",
                    id);

                return StatusCode(500, new
                {
                    message = "خطا در حذف اتاق."
                });
            }
        }

        // ==========================
        // Add Comment
        // ==========================

        [HttpPost("{roomId:int}/comments")]
        [Authorize]
        public async Task<ActionResult<RoomCommentDto>> AddComment(
            int roomId,
            [FromBody] RoomCommentCreateDto dto)
        {
            if (roomId <= 0)
                return BadRequest(new
                {
                    message = "شناسه اتاق معتبر نیست."
                });

            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.CommentText) ||
                dto.CommentText.Trim().Length < 3 ||
                dto.CommentText.Trim().Length > 1000)
            {
                return BadRequest(new
                {
                    message = "متن نظر باید بین ۳ تا ۱۰۰۰ کاراکتر باشد."
                });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(new
                {
                    message = "کاربر شناسایی نشد."
                });

            var roomExists = await _context.Rooms
                .AnyAsync(r => r.Id == roomId);

            if (!roomExists)
                return NotFound(new
                {
                    message = "اتاق موردنظر پیدا نشد."
                });

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return Unauthorized(new
                {
                    message = "حساب کاربری پیدا نشد."
                });

            var comment = new RoomComment
            {
                RoomId = roomId,
                UserId = userId,
                CommentText = dto.CommentText.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsConfirmed = false
            };

            try
            {
                _context.RoomComments.Add(comment);

                await _context.SaveChangesAsync();

                var result = new RoomCommentDto
                {
                    Id = comment.Id,
                    UserId = comment.UserId,
                    UserFullName = $"{user.Name} {user.LastName}",
                    CommentText = comment.CommentText,
                    CreatedAt = comment.CreatedAt
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error adding comment for room {RoomId}",
                    roomId);

                return StatusCode(500, new
                {
                    message = "خطا در ثبت نظر."
                });
            }
        }
    }
}
