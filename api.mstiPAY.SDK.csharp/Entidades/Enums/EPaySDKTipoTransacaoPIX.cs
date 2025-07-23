using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Tipo da Transação PIX
    /// 
    /// <para>1 - Imediata</para>
    /// <para>2 - ComVencimento</para>
    /// 
    /// </summary>
    [ComVisible(true)]
    public enum EPaySDKTipoTransacaoPIX
    {
        /// <summary>
        /// 1 = Imediata
        /// <para>Cobranca imediata</para>
        /// </summary>
        [XmlEnum("Imediata")]
        Imediata = 1,

        /// <summary>
        /// 2 = ComVencimento
        /// <para>Cobranca com vencimento</para>
        /// </summary>
        [XmlEnum("ComVencimento")]
        ComVencimento = 2
    }
}
