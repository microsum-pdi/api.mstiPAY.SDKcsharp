using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TransferenciaBancaria;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKTransferenciaBancariaService : PaySDKHttpService, IPaySDKTransferenciaBancariaService
    {
        public PaySDKTransferenciaBancariaService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<string>> ExecutarTransferenciaBancaria(PaySDKTransferenciaBancariaRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/pagar/transferencia");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<string>>(json);

                return GetResultVMFalhaConexaoAPI<string>();
            }
            catch
            {
                throw;
            }
        }
    }
}