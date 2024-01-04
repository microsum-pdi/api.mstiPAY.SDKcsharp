using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Gateway;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKGatewayService : PaySDKHttpService, IPaySDKGatewayService
    {
        public PaySDKGatewayService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> ExecutarConciliacaoBancaria(PaySDKGatewayRequisicaoViewModel entidade)
        {
            return await ExecutePostAsync("/api/conciliar/gateway", entidade);
        }

        public async Task<PaySDKResultVM<dynamic>> PagarViaGateway(PaySDKGatewayRequisicaoViewModel entidade)
        {
            return await ExecutePostAsync("/api/pagar/gateway", entidade);
        }

        private async Task<PaySDKResultVM<dynamic>> ExecutePostAsync(string path, PaySDKGatewayRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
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