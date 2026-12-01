
using Mehmansara.Data;
using Mehmansara.Dtos;
using Mehmansara.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mehmansara.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            AppDbContext context,
            IConfiguration config,
            ILogger<AuthController> logger)
        {
            _context = context;
            _config = config;
            _logger = logger;
        }

        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.PhoneNumber == dto.PhoneNumber);

            if (user == null ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return Unauthorized(new
                {
                    message = "شماره تلفن یا رمز عبور اشتباه است."
                });
            }

            bool passwordIsValid;

            try
            {
                passwordIsValid = BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Password hash verification failed for user {UserId}",
                    user.Id);

                return Unauthorized(new
                {
                    message = "شماره تلفن یا رمز عبور اشتباه است."
                });
            }

            if (!passwordIsValid)
            {
                return Unauthorized(new
                {
                    message = "شماره تلفن یا رمز عبور اشتباه است."
                });
            }

            try
            {
                var token = GenerateJwtToken(user);

                return Ok(new
                {
                    token,
                    user = new UserDto
                    {
                        Id = user.Id,
                        FirstName = user.Name,
                        LastName = user.LastName,
                        PhoneNumber = user.PhoneNumber,
                        IsAdmin = user.IsAdmin
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "JWT generation failed for user {UserId}",
                    user.Id);

                return StatusCode(500, new
                {
                    message = "خطایی هنگام ورود رخ داد."
                });
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey) ||
                Encoding.UTF8.GetByteCount(jwtKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT Key باید حداقل ۳۲ بایت باشد.");
            }

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "تنظیمات JWT Issuer و Audience معتبر نیستند.");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("userId", user.Id.ToString()),

                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Role,
                    user.IsAdmin ? "Admin" : "User")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
