
namespace Mehmansara.Models
{
    public class CommissionPayment
    {
        public int Id { get; set; }

        // مبلغ پرداخت‌شده
        public decimal Amount { get; set; }

        // شماره پیگیری بانکی
        public string TrackingNumber { get; set; } = string.Empty;

        // تاریخ ثبت پرداخت
        public DateTime PaymentDate { get; set; }

        // توضیحات اختیاری
        public string? Description { get; set; }

        // شناسه ادمینی که پرداخت را ثبت کرده
        public int AdminUserId { get; set; }

        // وضعیت پرداخت
        public string Status { get; set; } = "Pending";

        // تاریخ تأیید پرداخت
        public DateTime? ConfirmedAt { get; set; }
    }
}
