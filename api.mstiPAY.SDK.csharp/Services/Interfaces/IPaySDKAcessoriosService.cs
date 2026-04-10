using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Acessorios;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Acessorios;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKAcessoriosService
    {
        /// <summary>
        /// Gera uma lista de links de pagamento (Fatura)
        /// </summary>
        /// <param name="dados">Lista de dados para gerar os links de pagamento.</param>
        /// <returns>ResulVM com a lista de links gerados.</returns>
        Task<IPaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarCobranca(List<PaySDKDadosPagamentoViewModel> dados);
        
        /// <summary>
        /// Decodifica a chave de pagamento e retorna as informações para gerar um novo pagamento
        /// </summary>
        /// <param name="chaveDePagamento">Chave que deseja decodificar.</param>
        /// <returns>ResultVM com os dados contidos na chave de pagamento.</returns>
        Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPelaChaveDePagamento(string chaveDePagamento);
        
        /// <summary>
        /// Retorna o pagamento, através do id da fatura
        /// </summary>
        /// <param name="idfatura">ID da fatura que deseja buscar</param>
        /// <returns>ResultVM com os dados de pagamento.</returns>
        Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPeloIdDaFatura(string idfatura);

        /// <summary>
        /// Retorna o link administrativo do checkout com os dados criptogrados da sessão administrativa
        /// </summary>
        Task<IPaySDKResultVM<PaySDKLinkAdministrativoViewModel>> ObterLinkAdministrativo();
    }
}