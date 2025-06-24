using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Banco do boleto:
    /// 
    /// <para>1 - Bradesco</para> 
    /// <para>2 - BancoBrasil</para> 
    /// <para>3 - Sicoob</para>
    /// <para>4 - Sicredi</para>
    /// 
    /// </summary> 
    public enum EPaySDKBancoBoleto
    {
        /// 1 = Bradesco
        [XmlEnum("Bradesco")]
        Bradesco = 1,

        /// 2 = BancoBrasil
        [XmlEnum("BancoBrasil")]
        BancoBrasil = 2,

        /// 3 = Sicoob
        [XmlEnum("Sicoob")]
        Sicoob = 3,

        /// 3 = Sicoob
        [XmlEnum("Sicredi")]
        Sicredi = 4
    }
}