
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Mehmansara.Dtos
{
    public class RoomCreateDto
    {
        [Required(ErrorMessage = "نام اتاق الزامی است.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "نام اتاق باید بین ۲ تا ۱۰۰ کاراکتر باشد.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "توضیحات اتاق الزامی است.")]
        [StringLength(2000, MinimumLength = 5,
            ErrorMessage = "توضیحات باید بین ۵ تا ۲۰۰۰ کاراکتر باشد.")]
        public string Info { get; set; } = string.Empty;

        [Range(1, 1000000000,
            ErrorMessage = "قیمت باید بیشتر از صفر و حداکثر یک میلیارد باشد.")]
        public decimal Price { get; set; }

        public bool IsReserved { get; set; } = false;

        public IFormFile[] Images { get; set; } = Array.Empty<IFormFile>();
    }
}
