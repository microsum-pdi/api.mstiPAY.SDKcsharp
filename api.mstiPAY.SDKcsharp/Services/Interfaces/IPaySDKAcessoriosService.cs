using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKAcessoriosService
    {
        Task<PaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarLinkDePagamento(List<PaySDKDadosPagamentoViewModel> dados);
        Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> DecodificaChaveDePagamento(string chaveDePagamento);
        Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> BuscaPagamentoPorIDFatura(string idfatura);
    }
}