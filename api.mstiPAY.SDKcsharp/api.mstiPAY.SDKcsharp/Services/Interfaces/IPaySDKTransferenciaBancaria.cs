using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TransferenciaBancaria;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKTransferenciaBancaria
    {
        Task<PaySDKResultVM<string>> ExecutarTransferenciaBancaria(PaySDKTransferenciaBancariaRequisicaoViewModel entidade);
    }
}