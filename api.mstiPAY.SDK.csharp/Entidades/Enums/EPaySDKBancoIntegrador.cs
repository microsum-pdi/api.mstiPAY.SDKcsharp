using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Banco Integrado:
    /// 
    /// <para>1 - Bradesco</para> 
    /// <para>2 - BancoBrasil</para> 
    /// <para>3 - Sicoob</para>
    /// <para>4 - Sicredi</para>
    /// <para>5 - Santander</para>
    /// <para>6 - C6Bank</para>
    /// 
    /// </summary> 
    [ComVisible(true)]
    public enum EPaySDKBancoIntegrador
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

        /// 4 = Sicredi
        [XmlEnum("Sicredi")]
        Sicredi = 4,

        /// 5 = Santander
        [XmlEnum("Santander")]
        Santander = 5,

        /// 6 = C6Bank
        [XmlEnum("C6Bank")]
        C6Bank = 6
    }
}