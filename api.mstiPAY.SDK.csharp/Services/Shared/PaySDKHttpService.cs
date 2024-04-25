using System.Net.Http.Headers;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Resources;
using api.mstiEFD.SDK.csharp.Extensions;
using Newtonsoft.Json;
using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace api.mstiPAY.SDK.csharp.Services.Shared
{
    public class PaySDKHttpService
    {
        protected readonly HttpClient httpClient;
        protected readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKHttpService(PaySDKConfigAmbiente ambiente)
        {
            ambienteSDK = ambiente;
            ValidaAmbiente(ambiente);
            IServiceCollection services = new ServiceCollection();

            services.AddHttpClient();

            var serviceProvider   = services.BuildServiceProvider();
            var HttpClientFactory = serviceProvider.GetService<IHttpClientFactory>();

            httpClient = HttpClientFactory.CreateClient();
        }

        protected async Task<HttpResponseMessage> PostAsync<T>(T data, string url)
        {
            return await httpClient.SendAsync(ConfigHeaderBodyContent(data, "POST", url));
        }

        protected async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            ConfigHeaderUrlRequest();
            return await httpClient.DeleteAsync(url);
        }

        protected async Task<HttpResponseMessage> GetAsync(string url)
        {
            ConfigHeaderUrlRequest();
            return await httpClient.GetAsync(url);
        }

        protected async Task<HttpResponseMessage> PutAsync<T>(T data, string url)
        {
            return await httpClient.SendAsync(ConfigHeaderBodyContent(data, "PUT", url));
        }

        protected void ValidaAmbiente(PaySDKConfigAmbiente ambiente)
        {
            if(ambiente == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);
        }

        private void ConfigHeaderUrlRequest()
        {
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpClient.AddXApiKey(ambienteSDK.ApiKey);
        }

        private HttpRequestMessage ConfigHeaderBodyContent<T>(T data, string verb, string url)
        {
            var request = new HttpRequestMessage(new HttpMethod(verb), url);
            request.Headers.TryAddWithoutValidation("x-api-key", ambienteSDK.ApiKey);
            request.Content = new StringContent(JsonConvert.SerializeObject(data));
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            return request;
        }
    
        protected PaySDKResultVM<T> GetResultVMFalhaConexaoAPI<T>()
        {
            return new PaySDKResultVM<T>()
                    .WithStatusCode(EPaySDKHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
        }
    }
}