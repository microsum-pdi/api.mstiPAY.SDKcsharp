using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Gateway:
    /// 
    /// <para>1 - PagSeguro</para> 
    /// <para>2 - PayPal</para> 
    /// 
    /// </summary> 
    public enum EPaySDKServicoGateway
    {
        /// 1 = PagSeguro
        [XmlEnum("PagSeguro")]
        PagSeguro = 1,

        /// 2 = PayPal
        [XmlEnum("PayPal")]
        PayPal = 2
   
    }
}