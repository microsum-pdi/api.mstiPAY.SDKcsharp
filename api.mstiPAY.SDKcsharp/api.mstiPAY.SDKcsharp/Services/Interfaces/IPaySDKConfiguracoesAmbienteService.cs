using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKConfiguracoesAmbienteService
    {
        Task<PaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes();
        Task<EHttpStatusCode> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data);
    }
}