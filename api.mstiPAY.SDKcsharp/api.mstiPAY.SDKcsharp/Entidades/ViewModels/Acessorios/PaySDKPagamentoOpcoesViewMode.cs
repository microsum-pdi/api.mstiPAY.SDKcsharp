using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels
{
    public class PaySDKPagamentoOpcoesViewMode
    {
        /// <summary> 
        /// Tipos de pagamento aceitos 
        /// </summary> 
        public List<EPaySDKTipoIntegrador>? Tipos { get; set; }

        /// <summary>
        /// Quantidade máxima de parcelas
        /// </summary>
        public int Parcelas { get; set; }
    }
}