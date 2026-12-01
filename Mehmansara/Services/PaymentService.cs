
using System.Data;
using System.Text;
using System.Text.Json;
using Mehmansara.Data;
using Mehmansara.Models;
using Mehmansara.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Mehmansara.Services
{
    public class PaymentService : IPaymentService
    {
        private const decimal CommissionRate = 0.30m;
        private const decimal RialMultiplier = 10m;

        private readonly AppDbContext _context;
        private readonly ZarinpalSettings _settings;
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<PaymentService> _logger;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public PaymentService(
            AppDbContext context,
            IOptions<ZarinpalSettings> settings,
            HttpClient httpClient,
            IWebHostEnvironment environment,
            ILogger<PaymentService> logger)
        {
            _context = context;
            _settings = settings.Value;
            _httpClient = httpClient;
            _environment = environment;
            _logger = logger;
        }

        private bool IsSimulationEnabled =>
            _environment.IsDevelopment() &&
            _settings.EnableSimulation;

        private string CreateSimulationUrl(string authority)
        {
            return $"{_settings.CallbackUrl}" +
                   $"?Authority={Uri.EscapeDataString(authority)}&Status=OK";
        }

        // شروع پرداخت
        public async Task<(bool IsSuccess, string Message, string? PaymentUrl)>
            StartPaymentAsync(int bookingId, int userId)
        {
            Payment? payment = null;
            decimal amountToman;

            try
            {
                // بخش اول: بررسی رزرو و ایجاد رکورد پرداخت
                await using (var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable))
                {
                    var booking = await _context.Bookings
                        .Include(b => b.Room)
                        .FirstOrDefaultAsync(b => b.Id == bookingId);

                    if (booking == null)
                        return (false, "رزرو موردنظر پیدا نشد.", null);

                    if (booking.UserId != userId)
                        return (false, "شما اجازه پرداخت این رزرو را ندارید.", null);

                    if (booking.Status != "Pending")
                        return (false, "این رزرو قابل پرداخت نیست.", null);

                    if (booking.Room == null || booking.Room.Price <= 0)
                        return (false, "قیمت اتاق معتبر نیست.", null);

                    var nights = (booking.CheckOutDate.Date -
                                  booking.CheckInDate.Date).Days;

                    if (nights <= 0)
                        return (false, "تاریخ رزرو معتبر نیست.", null);

                    amountToman = booking.Room.Price * nights;

                    if (amountToman <= 0)
                        return (false, "مبلغ پرداخت معتبر نیست.", null);

                    // بررسی پرداخت قبلی
                    var existingPayment = await _context.Payments
                        .FirstOrDefaultAsync(p =>
                            p.BookingId == bookingId &&
                            p.Status == "Pending");

                    if (existingPayment != null)
                    {
                        if (!string.IsNullOrWhiteSpace(existingPayment.Authority))
                        {
                            var existingUrl = IsSimulationEnabled
                                ? CreateSimulationUrl(existingPayment.Authority)
                                : $"{_settings.StartPayUrl}{existingPayment.Authority}";

                            return (
                                true,
                                "درخواست پرداخت قبلی هنوز معتبر است.",
                                existingUrl
                            );
                        }

                        return (
                            false,
                            "درخواست پرداخت قبلی در حال پردازش است. کمی بعد دوباره تلاش کنید.",
                            null
                        );
                    }

                    payment = new Payment
                    {
                        BookingId = bookingId,
                        Amount = amountToman,
                        Status = "Pending",
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Payments.Add(payment);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }

                // بخش دوم: پرداخت آزمایشی
                if (IsSimulationEnabled)
                {
                    payment.Authority =
                        $"SIM-{Guid.NewGuid():N}";

                    await _context.SaveChangesAsync();

                    _logger.LogInformation(
                        "Simulation payment created for booking {BookingId}",
                        bookingId);

                    return (
                        true,
                        "پرداخت آزمایشی ایجاد شد.",
                        CreateSimulationUrl(payment.Authority)
                    );
                }

                // بخش سوم: درخواست واقعی زرین‌پال
                if (string.IsNullOrWhiteSpace(_settings.MerchantId) ||
                    string.IsNullOrWhiteSpace(_settings.PaymentRequestUrl) ||
                    string.IsNullOrWhiteSpace(_settings.StartPayUrl) ||
                    string.IsNullOrWhiteSpace(_settings.CallbackUrl))
                {
                    payment.Status = "Failed";
                    await _context.SaveChangesAsync();

                    return (
                        false,
                        "تنظیمات درگاه پرداخت کامل نیست.",
                        null
                    );
                }

                var amountRialDecimal = amountToman * RialMultiplier;

                if (amountRialDecimal > int.MaxValue ||
                    amountRialDecimal != decimal.Truncate(amountRialDecimal))
                {
                    payment.Status = "Failed";
                    await _context.SaveChangesAsync();

                    return (
                        false,
                        "مبلغ پرداخت قابل ارسال به درگاه نیست.",
                        null
                    );
                }

                var requestData = new
                {
                    merchant_id = _settings.MerchantId,
                    amount = (int)amountRialDecimal,
                    callback_url = _settings.CallbackUrl,
                    description = $"پرداخت رزرو شماره {bookingId}",
                    metadata = new
                    {
                        booking_id = bookingId,
                        payment_id = payment.Id
                    }
                };

                var requestJson = JsonSerializer.Serialize(requestData);

                using var content = new StringContent(
                    requestJson,
                    Encoding.UTF8,
                    "application/json");

                using var response = await _httpClient.PostAsync(
                    _settings.PaymentRequestUrl,
                    content);

                var responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Zarinpal request failed. HTTP: {StatusCode}, Response: {Response}",
                        response.StatusCode,
                        responseJson);

                    payment.Status = "Failed";
                    await _context.SaveChangesAsync();

                    return (false, "ارتباط با درگاه پرداخت برقرار نشد.", null);
                }

                var result =
                    JsonSerializer.Deserialize<ZarinpalPaymentRequestResponse>(
                        responseJson,
                        _jsonOptions);

                if (result?.Data == null ||
                    result.Data.Code != 100 ||
                    string.IsNullOrWhiteSpace(result.Data.Authority))
                {
                    _logger.LogError(
                        "Zarinpal did not return a valid authority. Response: {Response}",
                        responseJson);

                    payment.Status = "Failed";
                    await _context.SaveChangesAsync();

                    return (false, "دریافت لینک پرداخت از زرین‌پال ناموفق بود.", null);
                }

                payment.Authority = result.Data.Authority;

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Payment request created for booking {BookingId}",
                    bookingId);

                return (
                    true,
                    "درخواست پرداخت با موفقیت ایجاد شد.",
                    $"{_settings.StartPayUrl}{payment.Authority}"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while starting payment for booking {BookingId}",
                    bookingId);

                if (payment != null)
                {
                    try
                    {
                        payment.Status = "Failed";
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception saveException)
                    {
                        _logger.LogError(
                            saveException,
                            "Could not update failed payment {PaymentId}",
                            payment.Id);
                    }
                }

                return (false, "خطایی هنگام شروع پرداخت رخ داد.", null);
            }
        }

        // تأیید پرداخت
        public async Task<(bool IsSuccess, string Message, long? RefId)>
            VerifyPaymentAsync(string authority, string status)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(authority))
                    return (false, "شناسه پرداخت معتبر نیست.", null);

                if (!string.Equals(
                    status,
                    "OK",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "پرداخت توسط کاربر لغو شد یا ناموفق بود.", null);
                }

                // دریافت اطلاعات پرداخت
                var paymentInfo = await _context.Payments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Authority == authority);

                if (paymentInfo == null)
                    return (false, "پرداخت موردنظر پیدا نشد.", null);

                // جلوگیری از تأیید دوباره
                if (paymentInfo.Status == "Success")
                    return (true, "این پرداخت قبلاً تأیید شده است.", paymentInfo.RefId);

                if (paymentInfo.Status != "Pending")
                    return (false, "وضعیت پرداخت معتبر نیست.", null);

                var bookingInfo = await _context.Bookings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == paymentInfo.BookingId);

                if (bookingInfo == null || bookingInfo.Status != "Pending")
                    return (false, "وضعیت رزرو برای پرداخت معتبر نیست.", null);

                long refId;

                // تأیید پرداخت آزمایشی
                if (IsSimulationEnabled)
                {
                    if (!authority.StartsWith(
                        "SIM-",
                        StringComparison.Ordinal))
                    {
                        return (false, "شناسه پرداخت آزمایشی معتبر نیست.", null);
                    }

                    refId = DateTime.UtcNow.Ticks;
                }
                else
                {
                    // تأیید پرداخت واقعی در زرین‌پال
                    if (authority.StartsWith(
                        "SIM-",
                        StringComparison.Ordinal))
                    {
                        return (false, "پرداخت آزمایشی در این محیط مجاز نیست.", null);
                    }

                    var amountRialDecimal =
                        paymentInfo.Amount * RialMultiplier;

                    if (amountRialDecimal > int.MaxValue ||
                        amountRialDecimal != decimal.Truncate(amountRialDecimal))
                    {
                        return (false, "مبلغ پرداخت معتبر نیست.", null);
                    }

                    var verifyData = new
                    {
                        merchant_id = _settings.MerchantId,
                        amount = (int)amountRialDecimal,
                        authority = authority
                    };

                    var verifyJson = JsonSerializer.Serialize(verifyData);

                    using var content = new StringContent(
                        verifyJson,
                        Encoding.UTF8,
                        "application/json");

                    using var response = await _httpClient.PostAsync(
                        _settings.PaymentVerifyUrl,
                        content);

                    var responseJson =
                        await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError(
                            "Zarinpal verification HTTP error: {StatusCode}, Response: {Response}",
                            response.StatusCode,
                            responseJson);

                        return (false, "ارتباط با درگاه برای تأیید پرداخت ناموفق بود.", null);
                    }

                    var result =
                        JsonSerializer.Deserialize<ZarinpalPaymentVerifyResponse>(
                            responseJson,
                            _jsonOptions);

                    if (result?.Data == null ||
                        (result.Data.Code != 100 && result.Data.Code != 101))
                    {
                        _logger.LogWarning(
                            "Zarinpal verification failed. Response: {Response}",
                            responseJson);

                        return (false, "پرداخت توسط زرین‌پال تأیید نشد.", null);
                    }

                    refId = result.Data.Ref_Id;
                }

                // ثبت نتیجه در دیتابیس
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var payment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.Authority == authority);

                if (payment == null)
                    return (false, "پرداخت موردنظر پیدا نشد.", null);

                // اگر درخواست دیگری زودتر پرداخت را تأیید کرده باشد
                if (payment.Status == "Success")
                {
                    await transaction.CommitAsync();

                    return (
                        true,
                        "این پرداخت قبلاً تأیید شده است.",
                        payment.RefId
                    );
                }

                if (payment.Status != "Pending")
                    return (false, "وضعیت پرداخت معتبر نیست.", null);

                var booking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.Id == payment.BookingId);

                if (booking == null || booking.Status != "Pending")
                    return (false, "وضعیت رزرو برای تأیید پرداخت معتبر نیست.", null);

                // ثبت موفقیت پرداخت
                payment.Status = "Success";
                payment.RefId = refId;

                // تغییر وضعیت رزرو
                booking.Status = "Paid";

                // محاسبه کمیسیون
                var commission = await _context.Commissions
                    .FirstOrDefaultAsync();

                if (commission == null)
                {
                    commission = new Commission
                    {
                        TotalCommission = 0
                    };

                    _context.Commissions.Add(commission);
                }

                commission.TotalCommission +=
                    payment.Amount * CommissionRate;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Payment {PaymentId} verified successfully for booking {BookingId}",
                    payment.Id,
                    booking.Id);

                return (
                    true,
                    "پرداخت با موفقیت تأیید شد.",
                    refId
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while verifying payment with authority {Authority}",
                    authority);

                return (false, "خطایی هنگام تأیید پرداخت رخ داد.", null);
            }
        }
    }
}
