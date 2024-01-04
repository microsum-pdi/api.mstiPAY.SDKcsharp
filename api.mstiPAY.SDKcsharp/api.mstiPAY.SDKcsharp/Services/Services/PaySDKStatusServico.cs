using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKStatusServico : PaySDKHttpService, IPaySDKStatusServico
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKStatusServico(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        public async Task<PaySDKResultVM<PaySDKClienteViewModel>> GetClienteInfo()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/cliente");
                var response = await GetAsAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKClienteViewModel>>(json);

                return new PaySDKResultVM<PaySDKClienteViewModel>()
                    .WithStatusCode(EHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<List<string>>> HealthCheck()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/health");
                var response = await GetAsAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<List<string>>>(json);

                return new PaySDKResultVM<List<string>>()
                    .WithStatusCode(EHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }
    }
}