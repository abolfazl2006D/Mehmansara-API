
namespace Mehmansara.Models
{
    public class ZarinpalPaymentRequestResponse
    {
        public ZarinpalData? Data { get; set; }
        public ZarinpalError? Errors { get; set; }
    }

    public class ZarinpalPaymentVerifyResponse
    {
        public ZarinpalVerifyData? Data { get; set; }
        public ZarinpalError? Errors { get; set; }
    }

    public class ZarinpalData
    {
        public int Code { get; set; }
        public string? Message { get; set; }
        public string? Authority { get; set; }
        public string? Fee_Type { get; set; }
        public int Fee { get; set; }
    }

    public class ZarinpalVerifyData
    {
        public int Code { get; set; }
        public string? Message { get; set; }
        public long Ref_Id { get; set; }
        public string? Fee_Type { get; set; }
        public int Fee { get; set; }
    }

    public class ZarinpalError
    {
        public int? Code { get; set; }
        public string? Message { get; set; }
    }
}
