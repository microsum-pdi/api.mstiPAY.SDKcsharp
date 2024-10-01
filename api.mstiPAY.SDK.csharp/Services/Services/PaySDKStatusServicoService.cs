using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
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
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/health");
                var response = await GetAsync(URL);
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