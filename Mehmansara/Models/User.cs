
namespace Mehmansara.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        // رمز عبور به‌صورت هش‌شده ذخیره می‌شود
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();

        public virtual ICollection<RoomComment> RoomComments { get; set; }
            = new List<RoomComment>();
    }
}
