using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    public enum EPaySDKTEFTipoOperacao
    {
        ///<summary>
        /// 0 = Todas
        /// <para>Utilizado para filtros.</para>
        /// </summary>
        [XmlEnum("Todas")]
        Todas,

        /// 1 = Débito
        [XmlEnum("Débito")]
        Debito,

        /// 2 = Crédito
        [XmlEnum("Crédito")]
        Credito,

        /// 3 = Pix
        [XmlEnum("Pix")]
        Pix
    }
}