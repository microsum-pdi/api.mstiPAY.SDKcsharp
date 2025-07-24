using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineDebitoService
    {
        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de débito online
        /// </summary>
        /// <param name="model"></param>
        /// <returns>ResultVm com os dados da transação criada.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel model);
        
        /// <summary>
        /// Obtem todas as transações efetuadas
        /// </summary>
        /// <returns></returns>
        /// <param name="limite">Define o máximo de registros que pode ser retornado por requisição.</param>
        /// <param name="intervalo">Define quantos registros deve ser ignorado para que então selecione o limite definido.</param>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> GetAll(int limite = 100, int intervalo = 0);
        
        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string idTransacao);

        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="idfatura">Número da fatura.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idfatura);
        
        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações vinculada à integradora informada.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string idTransacao);

    }
}