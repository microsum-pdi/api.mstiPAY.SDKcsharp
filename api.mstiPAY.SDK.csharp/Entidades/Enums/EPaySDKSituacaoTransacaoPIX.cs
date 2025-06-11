using Newtonsoft.Json;
using System.Xml.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Situação da Transação PIX:
    /// 
    /// <para>1 - Ativa</para>
    /// <para>2 - Concluida</para>
    /// <para>3 - Removida_Recebedor</para>
    /// <para>4 - Removida_PSP</para>
    /// 
    /// </summary>
    public enum EPaySDKSituacaoTransacaoPIX
    {
        /// <summary>
        /// 1 - Ativa
        /// </summary>
        [JsonProperty("ATIVA")]
        [XmlEnum("Ativa")]
        Ativa = 1,

        /// <summary>
        /// 2 - Concluida
        /// </summary>
        [JsonProperty("CONCLUIDA")]
        [XmlEnum("Concluida")]
        Concluida = 2,

        /// <summary>
        /// 3 - Removida_Recebedor
        /// </summary>
        [JsonProperty("REMOVIDA_PELO_USUARIO_RECEBEDOR")]
        [XmlEnum("Removida_Recebedor")]
        Removida_Recebedor = 3,

        /// <summary>
        /// 4 - Removida_PSP
        /// </summary>
        [JsonProperty("Removida_Pelo_PSP")]
        [XmlEnum("Removida_PSP")]
        Removida_PSP = 4
    }
}
