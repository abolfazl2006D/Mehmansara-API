
namespace Mehmansara.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }

        public int RoomId { get; set; }

        public string RoomName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public string UserFullName { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public string? Status { get; set; }

        public BookingDto()
        {
        }

        public BookingDto(Mehmansara.Models.Booking booking)
        {
            Id = booking.Id;
            RoomId = booking.RoomId;

            RoomName = booking.Room?.Name ?? string.Empty;

            UserId = booking.UserId;

            UserFullName = string.Join(
                " ",
                new[]
                {
                    booking.User?.Name,
                    booking.User?.LastName
                }.Where(name => !string.IsNullOrWhiteSpace(name))
            );

            BookingDate = booking.BookingDate;
            CheckInDate = booking.CheckInDate;
            CheckOutDate = booking.CheckOutDate;
            Status = booking.Status;
        }
    }
}
