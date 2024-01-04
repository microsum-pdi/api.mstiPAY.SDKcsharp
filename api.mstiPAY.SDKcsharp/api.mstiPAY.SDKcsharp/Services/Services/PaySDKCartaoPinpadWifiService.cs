using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKCartaoPinpadWifiService : PaySDKHttpService, IPaySDKCartaoPinpadWiFiService
    {
        public PaySDKCartaoPinpadWifiService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> ExecutarPagamento(PaySDKOperacaoCartaoPinpadRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/pagar/cartao/pinpad/wifi");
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