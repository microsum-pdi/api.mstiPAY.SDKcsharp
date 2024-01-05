using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.PagamentoLink
{
    public class PaySDKPagarLinkRequisicaoViewModel
    {
         /// <summary> 
        /// Link:
        /// 
        /// <para>1 - Cielo</para> 
        /// <para>2 - Rede</para> 
        /// 
        /// </summary> 
        public EPaySDKServicoLink Link { get; set; }

        /// <summary>
        /// Valor do pagamento:
        /// </summary>
        public double Valor { get; set; }

        /// <summary>
        /// Token Link:
        /// </summary>
        public string Token { get; set; }
    }
}