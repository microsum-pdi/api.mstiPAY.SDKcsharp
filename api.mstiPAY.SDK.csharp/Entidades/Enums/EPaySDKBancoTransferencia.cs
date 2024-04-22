using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Banco da transferência:
    /// 
    /// <para>1 - Bradesco</para> 
    /// <para>2 - BancoBrasil</para> 
    /// 
    /// </summary> 
    public enum EPaySDKBancoTransferencia
    {
        /// 1 = Bradesco
        [XmlEnum("Bradesco")]
        Bradesco = 1,

        /// 2 = BancoBrasil
        [XmlEnum("BancoBrasil")]
        BancoBrasil = 2

    }
}