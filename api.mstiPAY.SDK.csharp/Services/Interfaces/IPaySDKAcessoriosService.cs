using api.mstiPAY.SDK.csharp.Entidades.ViewModels;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKAcessoriosService
    {
        /// <summary>
        /// Gera uma lista de links de pagamento.
        /// </summary>
        /// <param name="dados">Lista de dados para gerar os links de pagamento.</param>
        /// <returns>ResulVM com a lista de links gerados.</returns>
        Task<IPaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarLinkDePagamento(List<PaySDKDadosPagamentoViewModel> dados);
        
        /// <summary>
        /// Decodifica a chave de pagamento e retorna as informações para gerar um novo pagamento.
        /// </summary>
        /// <param name="chaveDePagamento">Chave que deseja decodificar.</param>
        /// <returns>ResultVM com os dados contidos na chave de pagamento.</returns>
        Task<IPaySDKResultVM<PaySDKDadosPagamentoViewModel>> DecodificaChaveDePagamento(string chaveDePagamento);
        
        /// <summary>
        /// Retorna o pagamento, atráves do ID da fatura.
        /// </summary>
        /// <param name="idfatura">ID da fatura que deseja buscar</param>
        /// <returns>ResultVM com os dados de pagamento.</returns>
        Task<IPaySDKResultVM<PaySDKDadosPagamentoViewModel>> BuscaPagamentoPorIDFatura(string idfatura);
    }
}