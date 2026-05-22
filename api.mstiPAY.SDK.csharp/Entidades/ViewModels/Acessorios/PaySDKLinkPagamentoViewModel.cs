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

        /// <summary>
        /// Dados da fatura vinculada ao link de pagamento
        /// </summary>
        public PaySDKFaturaViewModel Fatura { get; set; }

        /// <summary>
        /// Url do checkout com a chave de pagamento criptografada (link de pagamento)
        /// </summary>
        public string UrlCheckout { get; set; }
    }
}