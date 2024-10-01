using System.Net.Http;

namespace api.mstiEFD.SDK.csharp.Extensions
{
    public static class PaySDKHttpClientExtensions
    {
        /// <summary>
        /// Adiciona um token do cliente na propriedade "x-api-key" do header
        /// </summary>
        /// <param name="token">Token a ser adicionado</param>
        /// <returns></returns>
        public static HttpClient AddXApiKey(this HttpClient cliente, string token)
        {
            cliente.DefaultRequestHeaders.Add("x-api-key", token);
            return cliente;
        }

        public static HttpClient AddHeaderContent(this HttpClient cliente, string name, string value)
        {
            cliente.DefaultRequestHeaders.Add(name, value);
            return cliente;
        }

        public static HttpClient RemoveHeaderContent(this HttpClient cliente, string name)
        {
            cliente.DefaultRequestHeaders.Remove(name);
            return cliente;
        }
    }
}
