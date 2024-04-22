using System.Runtime.Serialization;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum  EPaySDKFinanceira
    {
        /// 1 = Elgin
        [XmlEnum("ELGIN")]
        [EnumMember(Value = "ELGIN")]
        ELGIN = 1,


        /// 2 = Sitef
        [XmlEnum("SITEF")]
        [EnumMember(Value = "SITEF")]
        SITEF = 2,


        /// 3 = CAPPTA
        [XmlEnum("CAPPTA")]
        [EnumMember(Value = "CAPPTA")]
        CAPPTA = 3,

        /// 4 = PayGo
        [XmlEnum("PAYGO")]
        [EnumMember(Value = "PAYGO")]
        PAYGO = 4,
    }
}