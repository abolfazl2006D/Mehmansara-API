
using Mehmansara.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Mehmansara.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("start/{bookingId}")]
        public async Task<IActionResult> StartPayment(int bookingId)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new
                {
                    message = "کاربر شناسایی نشد."
                });
            }

            var result = await _paymentService.StartPaymentAsync(
                bookingId,
                userId
            );

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                paymentUrl = result.PaymentUrl
            });
        }

        [HttpGet("verify")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyPayment(
            [FromQuery] string Authority,
            [FromQuery] string Status)
        {
            if (string.IsNullOrWhiteSpace(Authority) ||
                string.IsNullOrWhiteSpace(Status))
            {
                return BadRequest(new
                {
                    message = "اطلاعات بازگشتی پرداخت نامعتبر است."
                });
            }

            var result = await _paymentService.VerifyPaymentAsync(
                Authority,
                Status
            );

            if (!result.IsSuccess)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                refId = result.RefId
            });
        }
    }
}
