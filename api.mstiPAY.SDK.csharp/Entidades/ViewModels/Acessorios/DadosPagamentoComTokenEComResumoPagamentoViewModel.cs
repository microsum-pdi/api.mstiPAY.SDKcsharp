using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.Acessorios
{
    public class DadosPagamentoComTokenEComResumoPagamentoViewModel : PaySDKDadosPagamentoViewModel
    {
        public DadosPagamentoComTokenEComResumoPagamentoViewModel(
            EPaySDKTipoAmbiente ambiente,
            PaySDKDadosPagadorViewModel pagador,
            PaySDKFaturaViewModel fatura,
            PaySDKPagamentoOpcoesViewModel opcoes,
            string tokenClienteAmiPayCriptografadoAes,
            PaySDKBoletoRespostaViewModel boleto = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoCreditoOnline = null,
            PaySDKTransacaoCartaoOnlineRespostaViewModel pagamentoDebitoOnline = null
            )
            : base(ambiente, "", pagador, fatura, opcoes)
        {
            TokenClienteAmiPayCriptografadoAes = tokenClienteAmiPayCriptografadoAes;
            Boleto = boleto;
            PagamentoCreditoOnline = pagamentoCreditoOnline;
            PagamentoDebitoOnline = pagamentoDebitoOnline;

            fatura.AplicaMultaJuros(opcoes);
        }

        public string TokenClienteAmiPayCriptografadoAes { get; set; }

        public PaySDKBoletoRespostaViewModel Boleto { get; set; }
        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoCreditoOnline { get; set; }
        public PaySDKTransacaoCartaoOnlineRespostaViewModel PagamentoDebitoOnline { get; set; }
    }
}