using api.mstiPAY.SDKcsharp.Entidades.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    [JsonSchemaExtensionData("example",
    @"{
        ""IdTransacao"": ""69a04d082679078457980fb9"",
        ""Ambiente"": ""Homologação"",
        ""Sistema"": ""Elgin"",
        ""Tipo"": ""Credito"",
        ""Situacao"": ""Autorizada"",
        ""Data"": ""2026-02-26"",
        ""Valor"": ""12345"",
        ""IdFatura"": ""ABCDEF12345"",
        ""Estabelecimento"": ""41000040"",
        ""Terminal"": ""T5220002"",
        ""Operadora"": ""Cielo"",
        ""Bandeira"": ""MAESTRO"",
        ""NSU"": ""053801"",
        ""Parcelas"": ""2"",
        ""Autorizacao"": ""094043"",
        ""Mensagem"": ""APROVADA 123456"",
        ""ComprovanteDoCliente"": ""Comprovante do cliente retornado na Transação TEF"",
        ""ComprovanteDaLoja"": ""Comprovante da loja retornado na Transação TEF""
    }")]
    public class PaySDKTEFRespostaTransacaoVM : PaySDKTEFBaseTransacaoVM
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = 0)]
        [BsonIgnore]
        public string IdTransacao { get; set; }

        /// <summary>
        /// Situação da transação
        /// </summary>
        [JsonProperty(Order = 4)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKSituacaoTransacaoTEF Situacao { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 7)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Dados de Cancelamento da Transação TEF
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKTEFBaseTransacaoVM Cancelamento { get; set; }
    }
}
