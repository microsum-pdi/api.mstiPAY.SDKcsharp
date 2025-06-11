using System.Xml.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Tipo da Transação PIX
    /// 
    /// <para>1 - Cob</para>
    /// <para>2 - CobV</para>
    /// 
    /// </summary>
    public enum EPaySDKTipoTransacaoPIX
    {
        /// <summary>
        /// 1 = Cob
        /// <para>Cobranca imediata</para>
        /// </summary>
        [XmlEnum("Cob")]
        Cob = 1,

        /// <summary>
        /// 2 = CobV
        /// <para>Cobranca com vencimento</para>
        /// </summary>
        [XmlEnum("CobV")]
        CobV = 2
    }
}
