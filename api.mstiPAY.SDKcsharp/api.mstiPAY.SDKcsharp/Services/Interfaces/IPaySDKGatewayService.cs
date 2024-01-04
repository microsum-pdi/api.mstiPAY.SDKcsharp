using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Gateway;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKGatewayService
    {
        Task<PaySDKResultVM<dynamic>> PagarViaGateway(PaySDKGatewayRequisicaoViewModel entidade);
        Task<PaySDKResultVM<dynamic>> ExecutarConciliacaoBancaria(PaySDKGatewayRequisicaoViewModel entidade);
    }
}