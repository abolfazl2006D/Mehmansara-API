
namespace Mehmansara.Models
{
    public class ZarinpalSettings
    {
        public string MerchantId { get; set; } = string.Empty;

        public string PaymentRequestUrl { get; set; } = string.Empty;

        public string PaymentVerifyUrl { get; set; } = string.Empty;

        public string StartPayUrl { get; set; } = string.Empty;

        public string CallbackUrl { get; set; } = string.Empty;

        public bool EnableSimulation { get; set; } = false;
    }
}
