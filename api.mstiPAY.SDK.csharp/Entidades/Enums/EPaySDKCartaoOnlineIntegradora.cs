using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    [ComVisible(true)]
    public enum EPaySDKCartaoOnlineIntegradora
    {
        /// <summary>
        /// Transação processada pela "API Cielo eCommerce"
        /// <para>https://developercielo.github.io/manual/cielo-ecommerce</para>
        /// </summary>
        [JsonProperty(PropertyName = "Cielo_API_eCommerce", Required = Required.Always)]
        Cielo_API_eCommerce = 1,

        /// <summary>
        /// Transação processada pela "Rede"
        /// <para>https://www.userede.com.br/desenvolvedores/pt/home</para>
        /// </summary>
        [JsonProperty(PropertyName = "Redecard_eRede", Required = Required.Always)]
        Redecard_eRede = 2
    }
}