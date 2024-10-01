using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKStatusServicoService
    {
        /// <summary>
        /// Permite verificar se a API está funcionando.
        /// </summary>
        /// <returns>ResultVm com informações da API.</returns>
        Task<IPaySDKResultVM<string>> HealthCheck();
    }
}