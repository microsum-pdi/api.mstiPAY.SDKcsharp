using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKLinkPagamentoViewModel
    {
        public PaySDKLinkPagamentoViewModel()
        {
            Fatura = new PaySDKFaturaViewModel();
        }

        public PaySDKFaturaViewModel Fatura { get; set; }

        public string UrlCheckout { get; set; }
    }
}