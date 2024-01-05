using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKCartaoPinpadBluetoothService
    {
        Task<PaySDKResultVM<dynamic>> ExecutarPagamento(PaySDKPagarCartaoPinpadBluetoothRequisicaoViewModel entidade);
    }
}