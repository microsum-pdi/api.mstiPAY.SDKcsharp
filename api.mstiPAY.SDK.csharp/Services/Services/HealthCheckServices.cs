using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class HealthCheckServices : PaySDKHttpService, IPaySDKStatusServicoService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public HealthCheckServices(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }
        
        /// <summary>
        /// Permite verificar se a API está funcionando.
        /// </summary>
        /// <returns>ResultVm com informações da API.</returns>
        public async Task<IPaySDKResultVM<string>> HealthCheck()
        {
            string url = ambienteSDK.URL.TrimEnd('/') + "/api/pay/health";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                string json = await response.Content.ReadAsStringAsync();

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<string>>(json);

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<string>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível consultar status da API.Pay." + " - " 
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }
    }
}