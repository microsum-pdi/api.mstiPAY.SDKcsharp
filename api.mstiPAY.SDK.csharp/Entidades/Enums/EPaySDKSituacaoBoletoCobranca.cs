using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary>
    /// Situação do pagamento com boleto
    /// 
    /// <para>Pendente</para>
    /// <para>Cancelado</para>
    /// <para>Quitado</para>
    /// </summary>
    [ComVisible(true)]
    public enum EPaySDKSituacaoBoletoCobranca
    {
        /// <summary>
        /// Pendente
        /// </summary>
        [JsonProperty(PropertyName = "Pendente", Required = Required.Always)]
        Pendente,
        
        /// <summary>
        /// Cancelado - Baixa manual ou automática, não recebido pelo banco
        /// </summary>
        [JsonProperty(PropertyName = "Cancelado", Required = Required.Always)]
        Cancelado,

        /// <summary>
        /// Quitado - Recebido pelo banco
        /// </summary>
        [JsonProperty(PropertyName = "Quitado", Required = Required.Always)]
        Quitado,

    }
}