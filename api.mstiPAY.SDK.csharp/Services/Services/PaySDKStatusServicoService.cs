using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKStatusServicoService : GenericServices, IPaySDKStatusServicoService
    {
        public PaySDKStatusServicoService(PaySDKConfigAmbiente configAmbienteSDK): base(configAmbienteSDK) { }
        
        /// <summary>
        /// Permite verificar se a API está funcionando.
        /// </summary>
        /// <returns>ResultVm com informações da API.</returns>
        public async Task<IPaySDKResultVM<string>> HealthCheck()
        {
            var url = $"{configAmbienteSDK.URL.TrimEnd('/')}/pay/api/health";

            try
            {
                var response = await ExecutaGet(url);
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