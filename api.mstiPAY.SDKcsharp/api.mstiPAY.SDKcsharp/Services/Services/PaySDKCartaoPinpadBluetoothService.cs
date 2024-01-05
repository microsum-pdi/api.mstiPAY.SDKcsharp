using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKCartaoPinpadBluetoothService : PaySDKHttpService, IPaySDKCartaoPinpadBluetoothService
    {
        public PaySDKCartaoPinpadBluetoothService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> ExecutarPagamento(PaySDKPagarCartaoPinpadBluetoothRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/pagar/cartao/pinpad/bluetooth");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<dynamic>>(json);

                return GetResultVMFalhaConexaoAPI<dynamic>();
            }
            catch
            {
                throw;
            }
        }
    }
}