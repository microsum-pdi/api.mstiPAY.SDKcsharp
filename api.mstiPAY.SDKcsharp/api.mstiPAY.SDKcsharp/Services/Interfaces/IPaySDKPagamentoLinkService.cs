using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.PagamentoLink;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKPagamentoLinkService
    {
        Task<PaySDKResultVM<dynamic>> Pagar(PaySDKPagarLinkRequisicaoViewModel entidade); 
    }
}