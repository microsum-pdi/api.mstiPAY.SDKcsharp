using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Situação do pagamento com boleto
    /// 
    /// <para>Pendente  - (Em ser) - Identifica os títulos em carteira, que estiverem com a situação “em aberto” (vencidos e a vencer)</para>
    /// <para>Concluido - Baixados/Protestados/Liquidados</para>
    /// </summary>
    public enum EPaySDKSituacaoBoletoCobrancaNoBanco
    {
        /// <summary>
        /// Pendente - (Em ser) - Identifica os títulos em carteira, que estiverem com a situação “em aberto” (vencidos e a vencer)
        /// </summary>
        [JsonProperty(PropertyName = "Pendente", Required = Required.Always)]
        Pendente,

        /// <summary>
        /// Concluido - Baixados/Protestados/Liquidados
        /// </summary>
        [JsonProperty(PropertyName = "Concluido", Required = Required.Always)]
        Concluido,
    }
}
