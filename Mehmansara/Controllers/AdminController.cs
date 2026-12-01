
using Mehmansara.Data;
using Mehmansara.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mehmansara.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly AppDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IAdminService adminService,
            AppDbContext context,
            ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _context = context;
            _logger = logger;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var data = await _adminService.GetDashboardDataAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");
                return StatusCode(500, new
                {
                    message = "خطا در دریافت اطلاعات داشبورد."
                });
            }
        }

        [HttpGet("commission")]
        public async Task<IActionResult> GetCommission()
        {
            try
            {
                var commission =
                    await _adminService.GetTotalCommissionAsync();

                return Ok(new
                {
                    totalCommission = commission
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading total commission");
                return StatusCode(500, new
                {
                    message = "خطا در دریافت اطلاعات کمیسیون."
                });
            }
        }

        [HttpPost("pay-commission")]
        public IActionResult PayCommission()
        {
            return StatusCode(
                StatusCodes.Status501NotImplemented,
                new
                {
                    message = "سیستم پرداخت واقعی کمیسیون هنوز پیاده‌سازی نشده است."
                });
        }

        [HttpGet("comments/pending")]
        public async Task<IActionResult> GetPendingComments()
        {
            try
            {
                var comments = await _context.RoomComments
                    .AsNoTracking()
                    .Where(c => !c.IsConfirmed)
                    .OrderByDescending(c => c.CreatedAt)
                    .Select(c => new
                    {
                        c.Id,
                        c.CommentText,
                        c.CreatedAt,
                        UserName = c.User != null
                            ? c.User.Name + " " + c.User.LastName
                            : "کاربر حذف‌شده",
                        UserPhone = c.User != null
                            ? c.User.PhoneNumber
                            : null,
                        RoomName = c.Room != null
                            ? c.Room.Name
                            : "اتاق حذف‌شده"
                    })
                    .ToListAsync();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading pending comments");
                return StatusCode(500, new
                {
                    message = "خطا در دریافت نظرات تأییدنشده."
                });
            }
        }

        [HttpPut("comments/{id:int}/approve")]
        public async Task<IActionResult> ApproveComment(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "شناسه نظر معتبر نیست."
                });

            try
            {
                var comment = await _context.RoomComments
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                    return NotFound(new
                    {
                        message = "کامنت پیدا نشد."
                    });

                if (comment.IsConfirmed)
                    return BadRequest(new
                    {
                        message = "این کامنت قبلاً تأیید شده است."
                    });

                comment.IsConfirmed = true;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "کامنت با موفقیت تأیید شد."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving comment {CommentId}", id);
                return StatusCode(500, new
                {
                    message = "خطا در تأیید نظر."
                });
            }
        }

        [HttpDelete("comments/{id:int}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "شناسه نظر معتبر نیست."
                });

            try
            {
                var comment = await _context.RoomComments
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                    return NotFound(new
                    {
                        message = "کامنت پیدا نشد."
                    });

                _context.RoomComments.Remove(comment);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "کامنت با موفقیت حذف شد."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting comment {CommentId}", id);
                return StatusCode(500, new
                {
                    message = "خطا در حذف نظر."
                });
            }
        }
    }
}
