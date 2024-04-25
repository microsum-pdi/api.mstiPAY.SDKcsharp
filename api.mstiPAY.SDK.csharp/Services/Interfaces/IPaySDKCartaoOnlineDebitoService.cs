using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineDebitoService
    {
        /// <summary>
        /// Gera transação via cartão de débito.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>ResultVm com os dados da transação criada.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel model);
        
        /// <summary>
        /// Busca uma transação pelo ID da ta transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id);
        
        /// <summary>
        /// Busca uma transação pelo número da fatura.
        /// </summary>
        /// <param name="idfatura">Número da fatura.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura);
        
        /// <summary>
        /// Lista todas as transações vinculadas ao integrador.
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações vinculada à integradora informada.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id);

        /// <summary>
        /// Lista todas as transações efetuadas (paginada).
        /// </summary>
        /// <returns></returns>
        /// <param name="limite">Define o máximo de registros que pode ser retornado por requisição.</param>
        /// <param name="intervalo">Define quantos registros deve ser ignorado para que então selecione o limite definido.</param>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasAsTransacoes(int limite = 100, int intervalo = 0);
    }
}