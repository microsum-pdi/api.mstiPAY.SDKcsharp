namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKLinkPagamentoViewModel
    {
        public PaySDKLinkPagamentoViewModel()
        {
            Fatura = new();
        }

        public PaySDKFaturaViewModel? Fatura { get; set; }

        public string? UrlCheckout { get; set; }
    }
}