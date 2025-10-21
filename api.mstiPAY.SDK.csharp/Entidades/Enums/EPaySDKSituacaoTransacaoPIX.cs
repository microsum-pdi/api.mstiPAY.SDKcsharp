using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Situação da Transação PIX:
    /// 
    /// <para>Ativa</para>
    /// <para>Concluida</para>
    /// <para>CanceladaRecebedor</para>
    /// <para>CanceladaPagador</para>
    /// </summary>
    [ComVisible(true)]
    public enum EPaySDKSituacaoTransacaoPIX
    {
        /// <summary>
        /// Ativa
        /// </summary>
        [JsonProperty(PropertyName = "Ativa", Required = Required.Always)]
        Ativa,

        /// <summary>
        /// Concluida
        /// </summary>
        [JsonProperty(PropertyName = "Concluida", Required = Required.Always)]
        Concluida,

        /// <summary>
        /// CanceladaRecebedor
        /// </summary>
        [JsonProperty(PropertyName = "CanceladaRecebedor", Required = Required.Always)]
        CanceladaRecebedor,

        /// <summary>
        /// CanceladaPagador
        /// </summary>
        [JsonProperty(PropertyName = "CanceladaPagador", Required = Required.Always)]
        CanceladaPagador        
    }
}
