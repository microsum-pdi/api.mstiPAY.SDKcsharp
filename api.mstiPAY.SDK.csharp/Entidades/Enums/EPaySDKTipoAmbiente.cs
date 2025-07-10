using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary>
    /// Identificação do Ambiente
    /// 
    /// <para>1 - Produção</para> 
    /// <para>2 - Homologação</para> 
    ///</summary>
    [ComVisible(true)]
    public enum EPaySDKTipoAmbiente
    {
        /// <summary>
        /// Produção
        /// </summary>
        [JsonProperty(PropertyName = "Produção", Required = Required.Always)]
        Produção,

        /// <summary>
        /// Homologação
        /// </summary>
        [JsonProperty(PropertyName = "Homologação", Required = Required.Always)]
        Homologação,
    }
}