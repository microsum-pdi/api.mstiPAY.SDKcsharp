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
        ""FormaPagamento"": ""Parcelado"",
        ""TipoParcelamento"": ""Administradora"",
        ""Parcelas"": ""2"",
        ""Autorizacao"": ""094043"",
        ""Mensagem"": ""APROVADA 123456"",
        ""ComprovanteDoCliente"": ""Comprovante do cliente retornado na Transação TEF"",
        ""ComprovanteDaLoja"": ""Comprovante da loja retornado na Transação TEF""
    }")]
    public class PaySDKTEFRespostaTransacaoVM : PaySDKTEFCriarTransacaoVM
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = 0)]
        [BsonIgnore]
        public string IdTransacao { get; set; }

        /// <summary>
        /// Dados de Cancelamento da Transação TEF
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKTEFCancelarTransacaoVM Cancelamento { get; set; }
    }
}
