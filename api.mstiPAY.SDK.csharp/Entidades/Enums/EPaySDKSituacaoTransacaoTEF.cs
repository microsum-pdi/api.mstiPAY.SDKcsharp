using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    public enum EPaySDKSituacaoTransacaoTEF
    {
        /// <summary>
        /// Transação autorizada pelo provedor
        /// <para>**Utilizado para filtros</para>
        /// </summary>
        [JsonProperty(PropertyName = "Todas")]
        Todas,

        /// <summary>
        /// Transação autorizada pelo provedor
        /// </summary>
        [JsonProperty(PropertyName = "Autorizada")]
        Autorizada,

        /// <summary>
        /// Transação não autorizada pelo provedor
        /// </summary>
        [JsonProperty(PropertyName = "Nao_Autorizada")]
        Nao_Autorizada,

        /// <summary>
        /// Transação cancelada
        /// </summary>
        [JsonProperty(PropertyName = "Cancelada")]
        Cancelada,

        /// <summary>
        /// Transação em Erro
        /// </summary>
        [JsonProperty(PropertyName = "Erro")]
        Erro
    }
}
