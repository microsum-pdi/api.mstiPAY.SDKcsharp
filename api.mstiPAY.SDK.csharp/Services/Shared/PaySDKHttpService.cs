using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Resources;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Shared
{
    public class PaySDKHttpService
    {
        protected readonly HttpClient _httpClient;
        protected readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKHttpService(PaySDKConfigAmbiente ambiente)
        {
            ambienteSDK = ambiente;
            ValidaAmbiente(ambiente);
           
            if(ambiente.HttpClient == null)
            {
                _httpClient = new HttpClient();
            }
            else
            {
                _httpClient = ambiente.HttpClient;
            }
        }

        protected async Task<HttpResponseMessage> PostAsync<T>(T data, string url)
        {
            return await _httpClient.SendAsync(ConfigHeaderBodyContent(data, "POST", url));
        }

        protected async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            ConfigHeaderUrlRequest();
            return await _httpClient.DeleteAsync(url);
        }

        protected async Task<HttpResponseMessage> ExecutaGet(string url)
        {
            ConfigHeaderUrlRequest();
            return await _httpClient.GetAsync(url);
        }

        protected async Task<IPaySDKResultVM<T>> ExecuteGetPadrao<T>(string url)
        {
            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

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

        protected async Task<HttpResponseMessage> PutAsync<T>(T data, string url)
        {
            return await _httpClient.SendAsync(ConfigHeaderBodyContent(data, "PUT", url));
        }

        protected void ValidaAmbiente(PaySDKConfigAmbiente ambiente)
        {
            if(ambiente == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);
        }

        private void ConfigHeaderUrlRequest()
        {
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.AddXApiKey(ambienteSDK.ApiKey);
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
                    .WithStatusCode(EPaySDKHttpStatusCode.BadRequest)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
        }
    }
}