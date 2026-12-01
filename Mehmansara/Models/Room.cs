namespace Mehmansara.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Info { get; set; }
        public decimal Price { get; set; }
       // public int ReservedPrice { get; set; } = null;//مال قیمته کل رزرو

        public bool IsReserved { get; set; } = false;
        public string Images { get; set; }
       
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<RoomComment> RoomComments { get; set; }
    }
}
