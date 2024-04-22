using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Link:
    /// 
    /// <para>1 - Cielo</para> 
    /// <para>2 - Rede</para> 
    /// 
    /// </summary> 
    public enum EPaySDKServicoLink
    {
        /// 1 = Cielo
        [XmlEnum("Cielo")]
        Cielo = 1,

        /// 2 = Rede
        [XmlEnum("Rede")]
        Rede = 2
    }
}