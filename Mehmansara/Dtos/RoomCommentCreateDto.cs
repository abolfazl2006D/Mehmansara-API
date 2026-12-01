
using System.ComponentModel.DataAnnotations;

namespace Mehmansara.Dtos
{
    public class RoomCommentCreateDto
    {
        [Required(ErrorMessage = "متن نظر الزامی است.")]
        [StringLength(1000, MinimumLength = 3,
            ErrorMessage = "متن نظر باید بین ۳ تا ۱۰۰۰ کاراکتر باشد.")]
        public string CommentText { get; set; } = string.Empty;
    }
}
