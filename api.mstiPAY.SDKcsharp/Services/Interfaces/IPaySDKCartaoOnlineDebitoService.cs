using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineDebitoService
    {
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel model);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura);
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id);

        /// <summary>
        /// Obtem todas as transações efetuadas.
        /// </summary>
        /// <returns></returns>
        /// <param name="limite">Define o máximo de registros que pode ser retornado por requisição.</param>
        /// <param name="intervalo">Define quantos registros deve ser ignorado para que então selecione o limite definido.</param>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasAsTransacoes(int limite = 100, int intervalo = 0);
    }
}