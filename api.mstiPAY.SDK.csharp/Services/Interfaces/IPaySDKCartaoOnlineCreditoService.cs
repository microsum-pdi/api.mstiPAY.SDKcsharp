using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKCartaoOnlineCreditoService
    {
        /// <summary>
        /// Gera uma transação via cartão de crédito.
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar transação.</param>
        /// <returns>ResultVM com os dados da transação gerada.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade);
        
        /// <summary>
        /// Busca transação gerada previamente pelo ID da transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id);
        
        /// <summary>
        /// Busca transação gerada previamente pelo ID da fatura.
        /// </summary>
        /// <param name="id">ID da fatura.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroFatura(string idfatura);
        
        /// <summary>
        /// Busca um transação vinculada uma integradora.
        /// </summary>
        /// <param name="id">Identificação da integradora.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id);
        
        /// <summary>
        /// Executa o cancelamento de uma transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o resultado da operação de cancelamento.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string id);
        
        /// <summary>
        /// Lista todas as transações (paginada).
        /// </summary>
        /// <param name="limite">Define limite de quantos registro retornar por requisição.</param>
        /// <param name="intervalo">Define quantos registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações.</returns>
        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasTransacoes(int limite = 100, int intervalo = 0);
        
        /// <summary>
        /// É uma plataforma que permite o armazenamento seguro de dados sensíveis de cartão de crédito. Estes dados são transformados em um código criptografrado chamado de “token”, que poderá ser armazenado em banco de dados. Com a plataforma, a loja poderá oferecer recursos como “Compra com 1 clique” e “Retentativa de envio de transação”, sempre preservando a integridade e a confidencialidade das informações.
        /// </summary>
        /// <param name="entidade">Dados necessários para realizar a operação de tokenização.</param>
        /// <returns>ResultVM com o dados gerados.</returns>
        Task<PaySDKResultVM<PaySDKCartaoCreditoViewModel>> TokenizarCartao(PaySDKTokenizarCartaoCreditoViewModel entidade);

        Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string id);
    }
}