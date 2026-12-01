
using System.ComponentModel.DataAnnotations;

namespace Mehmansara.Dtos
{
    public class BookingUpdateDto
    {
        [Required(ErrorMessage = "تاریخ ورود الزامی است.")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "تاریخ خروج الزامی است.")]
        public DateTime CheckOutDate { get; set; }
    }
}
