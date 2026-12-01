using System.Collections.Generic;

namespace Mehmansara.Dtos
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalBookings { get; set; }
        public decimal MonthlyIncome { get; set; }
        public decimal TotalCommission { get; set; }
        public List<MonthlyBookingDto> MonthlyBookings { get; set; }
    }

    public class MonthlyBookingDto
    {
        public string MonthName { get; set; }
        public int Year { get; set; }
        public int BookingCount { get; set; }
    }
}