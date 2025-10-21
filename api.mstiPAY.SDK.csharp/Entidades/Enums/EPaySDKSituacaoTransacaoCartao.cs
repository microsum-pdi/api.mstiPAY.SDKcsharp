using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary>
    /// Situação do pagamento com boleto
    /// 
    /// <para>Pendente</para>
    /// <para>Autorizada</para>
    /// <para>Capturada</para>
    /// <para>Cancelada</para>
    /// <para>Negada</para>
    /// </summary>
    [ComVisible(true)]
    public enum EPaySDKSituacaoTransacaoCartao
    {
        /// <summary>
        /// Autorização pendente de autorização
        /// </summary>
        [JsonProperty(PropertyName = "Pendente", Required = Required.Always)]
        Pendente,

        /// <summary>
        /// Transação autorizada pelo provedor
        /// </summary>
        [JsonProperty(PropertyName = "Autorizada", Required = Required.Always)]
        Autorizada,

        /// <summary>
        /// Transação capturada
        /// </summary>
        [JsonProperty(PropertyName = "Capturada", Required = Required.Always)]
        Capturada,

        /// <summary>
        /// Transação cancelada
        /// </summary>
        [JsonProperty(PropertyName = "Cancelada", Required = Required.Always)]
        Cancelada,

        // <summary>
        /// Transação negada
        /// </summary>
        [JsonProperty(PropertyName = "Negada", Required = Required.Always)]
        Negada
    }
}