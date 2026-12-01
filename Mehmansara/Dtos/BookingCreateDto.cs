
using System.ComponentModel.DataAnnotations;

namespace Mehmansara.Dtos
{
    public class BookingCreateDto
    {
        [Required(ErrorMessage = "انتخاب اتاق الزامی است.")]
        [Range(1, int.MaxValue, ErrorMessage = "شناسه اتاق معتبر نیست.")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "تاریخ ورود الزامی است.")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "تاریخ خروج الزامی است.")]
        public DateTime CheckOutDate { get; set; }
    }
}
