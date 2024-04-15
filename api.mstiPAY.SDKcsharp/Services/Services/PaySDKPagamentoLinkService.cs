using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.PagamentoLink;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKPagamentoLinkService : PaySDKHttpService, IPaySDKPagamentoLinkService
    {
        public PaySDKPagamentoLinkService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> Pagar(PaySDKPagarLinkRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/pagar/link");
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