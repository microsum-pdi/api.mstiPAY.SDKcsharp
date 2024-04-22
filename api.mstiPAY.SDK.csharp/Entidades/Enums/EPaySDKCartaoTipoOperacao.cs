using System.Xml.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    public enum EPaySDKCartaoTipoOperacao
    {
        /// 1 = Débito
        [XmlEnum("Todas")]
        Todas = 0,

        /// 1 = Débito
        [XmlEnum("Débito")]
        Debito = 1,

        /// 2 = Crédito
        [XmlEnum("Crédito")]
        Credito = 2,

        /// 2 = Cancelamento
        [XmlEnum("Cancelamento")]
        Cancelamento = 3,

        /// 2 = Configuração
        [XmlEnum("Configuração")]
        Configuracao = 4,

        /// 2 = Reimpressão
        [XmlEnum("Reimpressão")]
        Reimpressao = 5,

        [XmlEnum("Administrativa")]
        Administrativa = 6,
    }
}