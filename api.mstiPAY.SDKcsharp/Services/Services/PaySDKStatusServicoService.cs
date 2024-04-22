using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKStatusServicoService : PaySDKHttpService, IPaySDKStatusServicoService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKStatusServicoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        /// <summary>
        /// Busca as informações do consumidor na API.
        /// </summary>
        /// <returns>ResultVM com os dados do consumidor.</returns>
        public async Task<PaySDKResultVM<PaySDKClienteViewModel>> GetInformacoesCliente()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/cliente");
                var response = await GetAsync(URL);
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

        /// <summary>
        /// Permite verificar se a API está funcionando.
        /// </summary>
        /// <returns>ResultVm com informações da API.</returns>
        public async Task<PaySDKResultVM<string>> HealthCheck()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/health");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<string>>(json);

                return new PaySDKResultVM<string>()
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