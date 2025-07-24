using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineCreditoService
    {
        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de crédito online
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar transação.</param>
        /// <returns>ResultVM com os dados da transação gerada.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade);
        
        /// <summary>
        /// Obtem todas as transações efetuadas
        /// </summary>
        /// <param name="limite">Define limite de quantos registro retornar por requisição.</param>
        /// <param name="intervalo">Define quantos registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> GetAll(int limite = 100, int intervalo = 0);
        
        /// <summary>
        /// Executa a captura do valor da uma transação
        /// </summary>
        /// <remarks>
        /// Deve ser utilizado quando a captura não é automatica
        /// </remarks>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da operação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string idTransacao);

        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string idTransacao);
        
        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="idfatura">ID da fatura.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idfatura);
        
        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificação da integradora.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string idTransacao);
        
        /// <summary>
        /// Executa o cancelamento de uma transação
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o resultado da operação de cancelamento.</returns>
        Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string idTransacao);
        
        /// <summary>
        /// Tokenizar cartão
        /// </summary>
        /// <remarks>
        /// É uma plataforma que permite o armazenamento seguro de dados sensíveis de cartão de crédito. Estes dados são transformados em um código criptografrado chamado de “token”, que poderá ser armazenado em banco de dados.
        /// Com a plataforma, a loja poderá oferecer recursos como “Compra com 1 clique” e “Retentativa de envio de transação”, sempre preservando a integridade e a confidencialidade das informações.
        /// </remarks>
        /// <param name="entidade">Dados necessários para realizar a operação de tokenização.</param>
        /// <returns>ResultVM com o dados gerados.</returns>
        Task<IPaySDKResultVM<PaySDKCartaoCreditoViewModel>> TokenizarCartao(PaySDKTokenizarCartaoCreditoViewModel entidade);

    }
}