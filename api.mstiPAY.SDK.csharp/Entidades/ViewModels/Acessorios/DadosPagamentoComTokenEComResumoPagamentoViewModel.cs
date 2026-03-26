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
            PaySDKFaturaViewModel fatura,
            PaySDKPagamentoOpcoesViewModel opcoes,
            string tokenClienteAmiPayCriptografadoAes,
            PaySDKBoletoRespostaViewModel boleto = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoCreditoOnline = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoDebitoOnline = null,
            PaySDKPixRespostaTransacaoVM pix = null, 
            PaySDKTEFRespostaTransacaoVM tef = null
            )
            : base(ambiente, pagador, fatura, opcoes)
        {
            TokenClienteAmiPayCriptografadoAes = tokenClienteAmiPayCriptografadoAes;
            Boleto = boleto;
            PagamentoCreditoOnline = pagamentoCreditoOnline;
            PagamentoDebitoOnline = pagamentoDebitoOnline;
            Pix = pix;

            fatura.AplicaMultaJuros(opcoes);
        }

        public string TokenClienteAmiPayCriptografadoAes { get; set; }

        public PaySDKBoletoRespostaViewModel Boleto { get; set; }

        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoCreditoOnline { get; set; }
        
        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoDebitoOnline { get; set; }

        public PaySDKPixRespostaTransacaoVM Pix { get; set; }

        public PaySDKTEFRespostaTransacaoVM TEF { get; set; }
    }
}