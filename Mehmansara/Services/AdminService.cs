
using Mehmansara.Data;
using Mehmansara.Dtos;
using Mehmansara.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Mehmansara.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // دریافت اطلاعات داشبورد
        // ==========================
        public async Task<AdminDashboardDto> GetDashboardDataAsync()
        {
            var now = DateTime.UtcNow;

            var startOfMonth = new DateTime(
                now.Year,
                now.Month,
                1
            );

            var startOfNextMonth = startOfMonth.AddMonths(1);

            var totalUsers = await _context.Users
                .AsNoTracking()
                .CountAsync();

            var totalBookings = await _context.Bookings
                .AsNoTracking()
                .CountAsync(b => b.Status == "Paid");

            // درآمد ماه جاری
            var monthlyIncome = await _context.Payments
                .AsNoTracking()
                .Where(p =>
                    p.Status == "Success" &&
                    p.CreatedAt >= startOfMonth &&
                    p.CreatedAt < startOfNextMonth)
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;

            // مجموع کمیسیون
            var commission = await _context.Commissions
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var totalCommission =
                commission?.TotalCommission ?? 0m;

            // گزارش رزروهای 12 ماه اخیر
            var monthlyBookings = new List<MonthlyBookingDto>();

            var persianCalendar = new PersianCalendar();
            var persianCulture = new CultureInfo("fa-IR");

            for (int i = 11; i >= 0; i--)
            {
                var monthDate = startOfMonth.AddMonths(-i);

                var monthStart = new DateTime(
                    monthDate.Year,
                    monthDate.Month,
                    1
                );

                var monthEnd = monthStart.AddMonths(1);

                var count = await _context.Bookings
                    .AsNoTracking()
                    .Where(b =>
                        b.Status == "Paid" &&
                        b.BookingDate >= monthStart &&
                        b.BookingDate < monthEnd)
                    .CountAsync();

                monthlyBookings.Add(new MonthlyBookingDto
                {
                    MonthName = monthDate.ToString(
                        "MMMM",
                        persianCulture
                    ),

                    Year = persianCalendar.GetYear(monthDate),

                    BookingCount = count
                });
            }

            return new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                TotalBookings = totalBookings,
                MonthlyIncome = monthlyIncome,
                TotalCommission = totalCommission,
                MonthlyBookings = monthlyBookings
            };
        }

        // ==========================
        // دریافت مجموع کمیسیون
        // ==========================
        public async Task<decimal> GetTotalCommissionAsync()
        {
            var commission = await _context.Commissions
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return commission?.TotalCommission ?? 0m;
        }

        // ==========================
        // پرداخت کمیسیون
        // ==========================
        // توجه:
        // تا زمانی که درگاه یا روش پرداخت واقعی
        // پیاده سازی نشده، کمیسیون نباید صفر شود.
        // این متد فعلاً هیچ تغییری در دیتابیس نمی‌دهد.
        // ==========================
        public Task<bool> PayCommissionAsync(string adminPhoneNumber)
        {
            return Task.FromResult(false);
        }
    }
}
