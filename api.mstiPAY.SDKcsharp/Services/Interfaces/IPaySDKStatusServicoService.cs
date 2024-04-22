using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKStatusServicoService
    {
        /// <summary>
        /// Permite verificar se a API está funcionando.
        /// </summary>
        /// <returns>ResultVm com informações da API.</returns>
        Task<PaySDKResultVM<string>> HealthCheck();
    }
}