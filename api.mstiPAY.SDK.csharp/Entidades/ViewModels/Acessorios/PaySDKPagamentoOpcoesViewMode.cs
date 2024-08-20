using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Resources;
using System.Collections.Generic;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKPagamentoOpcoesViewModel : PaySDKNotificavel
    {
        /// <summary> 
        /// Tipos de pagamento aceitos 
        /// </summary> 
        public List<EPaySDKTipoIntegrador> Tipos { get; set; }

        /// <summary>
        /// Quantidade máxima de parcelas
        /// </summary>
        public int Parcelas { get; set; }

        public DadosPagamentoInputOpcoesMultaVM Multa { get; set; }

        public DadosPagamentoInputOpcoesJuroVM Juro { get; set; }

        public PaySDKPagamentoOpcoesViewModel() { }

        public PaySDKPagamentoOpcoesViewModel(List<EPaySDKTipoIntegrador> tipos, int parcelas, DadosPagamentoInputOpcoesMultaVM multa, DadosPagamentoInputOpcoesJuroVM juro)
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

            if (int.TryParse(Juro.Porcentagem, out int juroOut))
            {
                if (juroOut < MIN_LIMITE_VALOR || juroOut > MAX_LIMITE_VALOR)
                    AddNotification("Opcoes.Juro", PaySDKDicionario.LinkDePagamentoOpcoesPercentualJuroInvalido);
            }
            else
            {
                AddNotification("Opcoes.Juro", PaySDKDicionario.LinkDePagamentoOpcoesPercentualJuroInvalido);
            }

            if (int.TryParse(Multa.Porcentagem, out int multaOut))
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