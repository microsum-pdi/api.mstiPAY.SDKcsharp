using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKTransacaoCartaoOnlineCancelamentoViewModel
    {
        public DateTime Data { get; set; }
        /// <summary>
        /// Status da Transação
        /// </summary>
        public string Situacao { get; set; }

        /// <summary>
        /// Código de retorno da Operação
        /// </summary>
        public int CodigoRazao { get; set; }

        /// <summary>
        /// Mensagem de retorno da Operaçãoes
        /// </summary>
        public string MensagemRazao { get; set; }

        /// <summary>
        /// Código de retorno do Provider
        /// </summary>
        public string CodigoRetornoProvedor { get; set; }

        /// <summary>
        /// Mensagem de retorno do Provider
        /// </summary>
        public string MensagemRetornoProvedor { get; set; }

        /// <summary>
        /// Código de retorno da adquirente
        /// </summary>
        public string CodigoRetorno { get; set; }

        /// <summary>
        /// Mensagem de retorno da adquirente
        /// </summary>
        public string MensagemRetorno { get; set; }

        /// <summary>
        /// Id da transação na adquirente
        /// </summary>
        public string IdTransacaoAdquirente { get; set; }

        /// <summary>
        /// Número da autorização, identico ao NSU
        /// </summary>
        public string NumeroAutorizacao { get; set; }

        /// <summary>
        /// Código de autorização
        /// </summary>
        public string CodigoAutorizacao { get; set; }
    }
}