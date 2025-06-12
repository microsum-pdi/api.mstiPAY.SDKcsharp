using Newtonsoft.Json;
using System.Xml.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Tipo da Transação PIX
    /// 
    /// <para>1 - CobrancaImediata</para>
    /// <para>2 - CobrancaComVencimento</para>
    /// 
    /// </summary>
    public enum EPaySDKTipoTransacaoPIX
    {
        /// <summary>
        /// 1 = CobrancaImediata
        /// <para>Cobranca imediata</para>
        /// </summary>
        [XmlEnum("CobrancaImediata")]
        CobrancaImediata = 1,

        /// <summary>
        /// 2 = CobrancaComVencimento
        /// <para>Cobranca com vencimento</para>
        /// </summary>
        [XmlEnum("CobrancaComVencimento")]
        CobrancaComVencimento = 2
    }
}
