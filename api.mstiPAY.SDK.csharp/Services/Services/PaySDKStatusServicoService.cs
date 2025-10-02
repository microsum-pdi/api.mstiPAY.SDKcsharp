using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Extensions;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKStatusServicoService : PaySDKHttpService, IPaySDKStatusServicoService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKStatusServicoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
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

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<string>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao consultar status da API."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }
    }
}