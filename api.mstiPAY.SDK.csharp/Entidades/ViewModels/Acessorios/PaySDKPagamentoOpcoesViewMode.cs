using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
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