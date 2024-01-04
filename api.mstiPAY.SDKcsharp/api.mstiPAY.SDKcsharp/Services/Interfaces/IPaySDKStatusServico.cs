using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKStatusServico
    {
        Task<PaySDKResultVM<string>> HealthCheck();
        Task<PaySDKResultVM<PaySDKClienteViewModel>> GetInformacoesCliente();
    }
}