using System.Runtime.Serialization;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum  EPaySDKFinanceira
    {
        /// 1 = Elgin
        [XmlEnum("Elgin")]
        [EnumMember(Value = "Elgin")]
        Elgin = 1,

        /// 2 = SiTef
        [XmlEnum("SiTef")]
        [EnumMember(Value = "SiTef")]
        SiTef = 2,

        /// 3 = Cappta
        [XmlEnum("Cappta")]
        [EnumMember(Value = "Cappta")]
        Cappta = 3,

        /// 4 = PayGo
        [XmlEnum("PayGo")]
        [EnumMember(Value = "PayGo")]
        PayGo = 4,
    }
}