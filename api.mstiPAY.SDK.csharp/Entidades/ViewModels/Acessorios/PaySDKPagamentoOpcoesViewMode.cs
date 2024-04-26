using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Resources;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKPagamentoOpcoesViewModel : PaySDKNotificavel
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

        public PaySDKPagamentoOpcoesViewModel() { }

        public PaySDKPagamentoOpcoesViewModel(List<EPaySDKTipoIntegrador> tipos, int parcelas, string multa, string juro)
        {
            Tipos    = tipos;
            Parcelas = parcelas;
            Multa    = multa;
            Juro     = juro;

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            const int MAX_LIMITE_VALOR = 10000;
            const int MIN_LIMITE_VALOR = 0;

            if (int.TryParse(Juro, out int juroOut))
            {
                if (juroOut < MIN_LIMITE_VALOR || juroOut > MAX_LIMITE_VALOR)
                    AddNotification("Opcoes.Juro", PaySDKDicionario.LinkDePagamentoOpcoesPercentualJuroInvalido);
            }
            else
            {
                AddNotification("Opcoes.Juro", PaySDKDicionario.LinkDePagamentoOpcoesPercentualJuroInvalido);
            }

            if (int.TryParse(Multa, out int multaOut))
            {
                if (multaOut < MIN_LIMITE_VALOR || multaOut > MAX_LIMITE_VALOR)
                    AddNotification("Opcoes.Multa", PaySDKDicionario.LinkDePagamentoOpcoesPercentualMultaInvalido);
            }
            else
            {
                AddNotification("Opcoes.Multa", PaySDKDicionario.LinkDePagamentoOpcoesPercentualMultaInvalido);
            }
        }
    }
}