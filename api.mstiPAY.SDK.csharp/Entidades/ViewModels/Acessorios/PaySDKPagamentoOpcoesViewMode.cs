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

        /// <summary> 
        /// Taxa percentual de multa por atraso. Será aplicada uma única vez
        /// <para></para> 
        /// 
        /// Os dois últimos caracteres representam os centavos
        /// <para>Ex.: "200" => "2,00%"</para> 
        /// <para>Ex.: "150" => "1,50%"</para> 
        /// <para></para> 
        /// 
        /// <para>- ValorMulta      = (Taxa * ValorOriginal)</para> 
        /// <para>- TotalAtualizado = (ValorOriginal + ValorMulta + ValorJuro)</para> 
        /// </summary>
        public string Multa { get; set; }

        /// <summary> 
        /// Taxa percentual de juro diário
        /// <para></para> 
        /// 
        /// Os dois últimos caracteres representam os centavos
        /// <para>Ex.: "200" => "2,00%"</para> 
        /// <para>Ex.: "150" => "1,50%"</para> 
        /// <para></para> 
        /// 
        /// <para>- ValorJuro       = (Taxa * ValorOriginal) * DiasVencido</para> 
        /// <para>- TotalAtualizado = (ValorOriginal + ValorMulta + ValorJuro)</para> 
        /// </summary>
        public string Juro { get; set; }
    }
}