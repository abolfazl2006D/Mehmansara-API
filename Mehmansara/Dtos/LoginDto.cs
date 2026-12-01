
using System.ComponentModel.DataAnnotations;

namespace Mehmansara.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage = "شماره تلفن الزامی است.")]
        [Phone(ErrorMessage = "شماره تلفن معتبر نیست.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        public string Password { get; set; } = string.Empty;
    }
}
