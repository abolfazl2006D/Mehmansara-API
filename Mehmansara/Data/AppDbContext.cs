
using Mehmansara.Models;
using Microsoft.EntityFrameworkCore;

namespace Mehmansara.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<CommissionPayment> CommissionPayments { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<RoomComment> RoomComments { get; set; }
        public DbSet<Commission> Commissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // جلوگیری از ثبت شماره تلفن تکراری
            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // رابطه رزرو و اتاق
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // رابطه رزرو و کاربر
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // رابطه نظر و اتاق
            modelBuilder.Entity<RoomComment>()
                .HasOne(rc => rc.Room)
                .WithMany(r => r.RoomComments)
                .HasForeignKey(rc => rc.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // رابطه نظر و کاربر
            modelBuilder.Entity<RoomComment>()
                .HasOne(rc => rc.User)
                .WithMany(u => u.RoomComments)
                .HasForeignKey(rc => rc.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // رابطه پرداخت و رزرو
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany()
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // جلوگیری از ثبت Authority تکراری
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.Authority)
                .IsUnique()
                .HasFilter("[Authority] IS NOT NULL");

            // جلوگیری از ثبت RefId تکراری
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.RefId)
                .IsUnique()
                .HasFilter("[RefId] IS NOT NULL");

            // جلوگیری از ثبت شماره پیگیری تکراری کمیسیون
            modelBuilder.Entity<CommissionPayment>()
                .HasIndex(p => p.TrackingNumber)
                .IsUnique();

            // اطلاعات اولیه کمیسیون
            modelBuilder.Entity<Commission>().HasData(new Commission
            {
                Id = 1,
                TotalCommission = 0,
                lastPaidDate = new DateTime(2024, 1, 1),
                UpdatedAt = new DateTime(2024, 1, 1)
            });

            // ادمین اولیه
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "ابوالفضل",
                LastName = "دلاور",
                PhoneNumber = "09120000000",
                PasswordHash = string.Empty,
                IsAdmin = true
            });
        }
    }
}
