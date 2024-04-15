using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineCreditoService
    {
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string id);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroFatura(string idfatura);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string id);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasTransacoes(int limite, int intervalo);
        Task<PaySDKResultVM<PaySDKCartaoCreditoViewModel>> TokenizarCartao(PaySDKTokenizarCartaoCreditoViewModel entidade);
    }
}