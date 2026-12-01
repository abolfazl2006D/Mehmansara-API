namespace Mehmansara.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<(bool IsSuccess, string Message, string? PaymentUrl)> StartPaymentAsync(int bookingId, int userId);  // ← userId اضافه شد
        Task<(bool IsSuccess, string Message, long? RefId)> VerifyPaymentAsync(string authority, string status);
    }
}
