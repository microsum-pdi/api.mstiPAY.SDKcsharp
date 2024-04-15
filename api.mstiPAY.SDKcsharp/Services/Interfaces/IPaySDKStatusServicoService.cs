using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKStatusServicoService
    {
        Task<PaySDKResultVM<string>> HealthCheck();
        Task<PaySDKResultVM<PaySDKClienteViewModel>> GetInformacoesCliente();
    }
}