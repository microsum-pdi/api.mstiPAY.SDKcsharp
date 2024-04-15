using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKExtratoBancarioService
    {
        Task<PaySDKResultVM<dynamic>> Pagar(PaySDKConciliarExtratoBancarioViewModel entidade);
    }
}