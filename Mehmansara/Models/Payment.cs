namespace Mehmansara.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; } = "Pending";
        // Pending, Success, Failed

        public string? Authority { get; set; }

        public long? RefId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
