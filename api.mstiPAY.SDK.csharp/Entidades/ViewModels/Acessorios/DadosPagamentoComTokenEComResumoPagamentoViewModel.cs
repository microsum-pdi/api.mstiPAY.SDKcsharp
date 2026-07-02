using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.Acessorios
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class DadosPagamentoComTokenEComResumoPagamentoViewModel : PaySDKDadosPagamentoViewModel
    {
        public DadosPagamentoComTokenEComResumoPagamentoViewModel() { }

        public DadosPagamentoComTokenEComResumoPagamentoViewModel(
            EPaySDKTipoAmbiente ambiente,
            PaySDKDadosPagadorViewModel pagador,
            PaySDKDadosRecebedorViewModel recebedor,
            PaySDKFaturaViewModel fatura,
            PaySDKPagamentoOpcoesViewModel opcoes,
            string tokenClienteAmiPayCriptografadoAes,
            PaySDKBoletoRespostaViewModel boleto = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoCreditoOnline = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoDebitoOnline = null,
            PaySDKPixRespostaTransacaoVM pix = null, 
            PaySDKTEFRespostaTransacaoVM tef = null
            )
            : base(ambiente, pagador, recebedor, fatura, opcoes)
        {
            TokenClienteAmiPayCriptografadoAes = tokenClienteAmiPayCriptografadoAes;
            Boleto = boleto;
            PagamentoCreditoOnline = pagamentoCreditoOnline;
            PagamentoDebitoOnline = pagamentoDebitoOnline;
            Pix = pix;

            fatura.AplicaMultaJuros(opcoes);
        }

        /// <summary>
        /// Token do cliente criptografado
        /// </summary>
        public string TokenClienteAmiPayCriptografadoAes { get; set; }

        /// <summary>
        /// Dados do pagamento via boleto
        /// </summary>
        public PaySDKBoletoRespostaViewModel Boleto { get; set; }

        /// <summary>
        /// Dados do pagamento via cartão de crédito
        /// </summary>
        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoCreditoOnline { get; set; }
        
        /// <summary>
        /// Dados do pagamento via cartão de débito
        /// </summary>
        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoDebitoOnline { get; set; }

        /// <summary>
        /// Dados do pagamento via Pix
        /// </summary>
        public PaySDKPixRespostaTransacaoVM Pix { get; set; }

        /// <summary>
        /// Dados do pagamento via TEF
        /// </summary>
        public PaySDKTEFRespostaTransacaoVM TEF { get; set; }
    }
}