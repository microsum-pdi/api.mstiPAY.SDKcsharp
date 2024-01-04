using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKConfiguracoesAmbiente
    {
        Task<PaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes();
        Task<EHttpStatusCode> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data);
    }
}