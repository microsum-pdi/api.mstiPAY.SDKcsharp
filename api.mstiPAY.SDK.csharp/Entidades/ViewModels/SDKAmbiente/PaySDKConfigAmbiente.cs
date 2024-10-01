using System.Net.Http;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKConfigAmbiente
    {
        public PaySDKConfigAmbiente()
        {
        }

        public PaySDKConfigAmbiente(string apiKey, string url)
        {
            ApiKey = apiKey;
            URL    = url;
        }

        public string ApiKey { get; set; }

        public string URL { get; set; }

        public string BuildUrl(string externalUrl)
        {
            if(URL.EndsWith("/") && externalUrl.StartsWith("/"))
                URL = URL.Remove(URL.Length - 1);

            return $"{URL}{externalUrl}";
        }

        public bool IsAmbienteValido()
        {
            return !string.IsNullOrEmpty(ApiKey) &&
                   !string.IsNullOrEmpty(URL)    ;
        }

        public HttpClient HttpClient { get; set; }
    }
}