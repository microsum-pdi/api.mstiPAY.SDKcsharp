using api.mstiPAY.SDKcsharp.Entidades.Enums;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixsRespostaConsultaTransacoesResumido
    {
        /// <summary>
        /// O campo txid determina o identificador da transação.
        /// </summary>
        public string TxId { get; set; }

        /// <summary>
        /// Indica o momento em que foi criada a cobrança.
        /// </summary>
        public string DataCriacao { get; set; }

        /// <summary>
        /// Data de expiração da cobrança imediata
        /// </summary>
        public string DataExpiracao { get; set; }

        /// <summary>
        /// É a data de vencimento da cobrança.
        /// </summary>
        public string DataVencimento { get; set; }

        /// <summary>
        /// Valor original da Cobrança
        /// </summary>
        public string ValorOriginal { get; set; }

        /// <summary>
        /// Situaçao da Transação Pix
        /// </summary>
        public EPaySDKSituacaoTransacaoPIX Situacao { get; set; }

        /// <summary>
        /// Valor pago pelo pagador
        /// </summary>
        public string ValorPago { get; set; }

        /// <summary>
        /// Data do pagamento/baixa da Transação
        /// </summary>
        public string DataPagamentoBaixa { get; set; }
    }
}
