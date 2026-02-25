using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.WebHooks
{
    [JsonSchemaExtensionData("example",
@"{
    ""IdFatura"": ""123"",
    ""PayID"": ""6220da0ec912781016a1fa27"",
    ""Data"": ""2022-05-11"",
    ""Hora"": ""16:47:35"",
    ""Valor"": ""150099"",
    ""Forma"": ""credito"",
    ""SituacaoBoleto"": ""Pendente"",
    ""SituacaoCartao"": ""Pendente"",
    ""SituacaoPix"": ""Concluida""
}
")]
    public class PayLoadWebHook
    {
        /// <summary>
        /// Id da fatura que gerou o recebimento
        /// </summary>
        public string IdFatura { get; set; }

        /// <summary>
        /// Id do documento na amiPay
        /// </summary>
        public string PayID { get; set; }

        /// <summary>
        /// Formato: yyyy-MM-dd
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// Formato: hh:mm:ss
        /// </summary>
        public string Hora { get; set; }

        /// <summary>
        /// Formato: Número sem vírgula. Os dois últimos caracteres são os centavos: 150099 = R$ 1500,99
        /// </summary>
        public string Valor { get; set; }

        /// <summary> 
        /// Forma de pagamento:
        /// 
        /// <para>boleto</para> 
        /// <para>credito</para> 
        /// <para>debito</para> 
        /// <para>pix</para> 
        /// </summary> 
        public string Forma { get; set; }

        /// <summary>
        /// Situação do recebimento com boleto
        /// </summary>
        public EPaySDKSituacaoBoletoCobranca SituacaoBoleto { get; set; }

        /// <summary>
        /// Situação do recebimento no cartão
        /// </summary>
        public EPaySDKSituacaoTransacaoCartao SituacaoCartao { get; set; }

        /// <summary>
        /// Situação do recebimento Pix
        /// </summary>
        public EPaySDKSituacaoTransacaoPix SituacaoPix { get; set; }
    }
}
