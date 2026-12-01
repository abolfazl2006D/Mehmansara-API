namespace Mehmansara.Dtos
{
    public class RoomAvailabilityDto
    {
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public bool IsAvailable { get; set; }
    }
}
