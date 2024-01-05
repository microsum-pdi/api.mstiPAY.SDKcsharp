using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKExtratoBancarioService : PaySDKHttpService, IPaySDKExtratoBancarioService
    {
        public PaySDKExtratoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> Pagar(PaySDKConciliarExtratoBancarioViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<dynamic>(json);

                return GetResultVMFalhaConexaoAPI<dynamic>();
            }
            catch
            {
                throw;
            }
        }
    }
}