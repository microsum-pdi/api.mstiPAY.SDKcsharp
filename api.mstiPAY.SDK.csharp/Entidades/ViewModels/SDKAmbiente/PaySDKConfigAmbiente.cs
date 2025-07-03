using System.Net.Http;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKConfigAmbiente
    {
        public PaySDKConfigAmbiente()
        {
        }

        public PaySDKConfigAmbiente(string token, string url)
        {
            Token = token;
            URL    = url;
        }

        public string Token { get; set; }

        public string URL { get; set; }

        public string BuildUrl(string externalUrl)
        {
            return $"{URL.TrimEnd('/')}{externalUrl}";
        }

        public bool IsAmbienteValido()
        {
            return !string.IsNullOrEmpty(Token) &&
                   !string.IsNullOrEmpty(URL)    ;
        }

        public HttpClient HttpClient { get; set; }
    }
}