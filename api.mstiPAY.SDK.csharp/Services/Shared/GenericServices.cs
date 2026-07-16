using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Resources;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Shared
{
    public class GenericServices : BaseRetryRequestService
    {
        public GenericServices(PaySDKConfigAmbiente configAmbienteSDK): base(configAmbienteSDK) { }

        protected async Task<HttpResponseMessage> ExecutaPut(string url)
        {
            return await SendRequestWithRetry(HttpMethod.Put, url);
        }

        protected async Task<HttpResponseMessage> ExecutaPut<T>(T dados, string url)
        {
            return await SendRequestWithRetry(HttpMethod.Put, url, dados);
        }

        protected async Task<HttpResponseMessage> ExecutaPatch<T>(T dados, string url)
        {
            return await SendRequestWithRetry(new HttpMethod("PATCH"), url, dados);
        }

        protected async Task<HttpResponseMessage> ExecutaPost<T>(T dados, string url)
        {
            return await SendRequestWithRetry(HttpMethod.Post, url, dados);
        }

        protected async Task<HttpResponseMessage> ExecutaGet(string url)
        {
            return await SendRequestWithRetry(HttpMethod.Get, url);
        }

        protected async Task<HttpResponseMessage> ExecutaDelete(string url)
        {
            return await SendRequestWithRetry(HttpMethod.Delete, url);
        }

        protected async Task<IPaySDKResultVM<T>> ExecuteGet<T>(string url)
        {
            try
            {
                var response = await ExecutaGet(url);
                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<T>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<T>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao realizar requisição GET."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        protected PaySDKResultVM<T> GetResultVMFalhaConexaoAPI<T>()
        {
            return new PaySDKResultVM<T>()
                    .WithStatusCode(EPaySDKHttpStatusCode.BadRequest)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
        }
    }
}
