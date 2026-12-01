public class Commission
{
    public int Id { get; set; }
    public decimal TotalCommission { get; set; }
    public DateTime? lastPaidDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
}