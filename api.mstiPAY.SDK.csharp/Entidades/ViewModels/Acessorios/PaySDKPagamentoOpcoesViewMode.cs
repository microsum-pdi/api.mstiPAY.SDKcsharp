using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagamentoOpcoesViewModel : PaySDKNotificavel
    {
        /// <summary> 
        /// Tipos de pagamento aceitos 
        /// </summary> 
        public EPaySDKTipoIntegrador[] Tipos { get; set; }

        /// <summary>
        /// Quantidade máxima de parcelas
        /// </summary>
        public int Parcelas { get; set; }

        /// <summary>
        /// Dados de multa
        /// </summary>
        public DadosPagamentoInputOpcoesMultaVM Multa { get; set; }

        /// <summary>
        /// Dados de juros
        /// </summary>
        public DadosPagamentoInputOpcoesJuroVM Juro { get; set; }

        public PaySDKPagamentoOpcoesViewModel() { }

        public PaySDKPagamentoOpcoesViewModel(EPaySDKTipoIntegrador[] tipos, int parcelas, DadosPagamentoInputOpcoesMultaVM multa, DadosPagamentoInputOpcoesJuroVM juro)
        {
            Tipos    = tipos;
            Parcelas = parcelas;
            Multa    = multa;
            Juro     = juro;

            ExecutaValidacoes();
        }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            const int MAX_LIMITE_VALOR = 10000;
            const int MIN_LIMITE_VALOR = 0;

            if (!int.TryParse(Juro?.Porcentagem, out int juroOut) || juroOut < MIN_LIMITE_VALOR || juroOut > MAX_LIMITE_VALOR)
            {
                AddNotification("Opcoes.Juro: " + PaySDKDicionario.LinkDePagamentoOpcoesPercentualJuroInvalido);
            }

            if (!int.TryParse(Multa?.Porcentagem, out int multaOut) || multaOut < MIN_LIMITE_VALOR || multaOut > MAX_LIMITE_VALOR)
            {
                AddNotification("Opcoes.Multa: " + PaySDKDicionario.LinkDePagamentoOpcoesPercentualMultaInvalido);
            }
        }
    }
}