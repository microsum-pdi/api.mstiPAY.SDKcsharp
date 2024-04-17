using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKConfiguracoesService : PaySDKHttpService, IPaySDKConfiguracoesService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;
        private const string URL_PATH = "/api/config";

        public PaySDKConfiguracoesService(PaySDKConfigAmbiente ambienteSDK):base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        public async Task<EHttpStatusCode> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(URL_PATH);
                var response = await PostAsync(data, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(json).HttpStatusCode;

                return EHttpStatusCode.ServiceUnavailable;
            }   
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(URL_PATH);
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(json);

                return new PaySDKResultVM<PaySDKConfiguracoesViewModel>()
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