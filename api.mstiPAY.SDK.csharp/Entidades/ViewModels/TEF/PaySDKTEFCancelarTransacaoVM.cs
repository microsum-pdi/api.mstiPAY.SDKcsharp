using api.mstiPAY.SDK.csharp.Extensions;
using api.mstiPAY.SDKcsharp.Resources;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    [JsonSchemaExtensionData("example",
    @"{
        ""IdTransacaoCancelar"": ""69a04d082679078457980fb9"",
        ""Ambiente"": ""Homologação"",
        ""Sistema"": ""Elgin"",
        ""Tipo"": ""Credito"",
        ""Data"": ""2026-02-26"",
        ""Valor"": ""12345"",
        ""Estabelecimento"": ""41000040"",
        ""Terminal"": ""T5220002"",
        ""Operadora"": ""Cielo"",
        ""Bandeira"": ""MAESTRO"",
        ""NSU"": ""053904"",
        ""FormaPagamento"": ""Parcelado"",
        ""TipoParcelamento"": ""Administradora"",
        ""Parcelas"": ""2"",
        ""Autorizacao"": ""110325"",
        ""Mensagem"": ""CANCELAMENTO OK"",
        ""ComprovanteDoCliente"": ""Comprovante de cancelamento do cliente retornado na Transação TEF"",
        ""ComprovanteDaLoja"": ""Comprovante de cancelamento da loja retornado na Transação TEF""
    }")]
    public class PaySDKTEFCancelarTransacaoVM : PaySDKTEFBaseTransacaoVM
    {
        /// <summary>
        /// ID da Transação TEF que será cancelada no banco da AMIPay.
        /// </summary>
        [JsonProperty(Order = 0)]
        [BsonIgnore]
        public string IdTransacaoCancelar { get; set; }

        public override void ExecutaValidacoes()
        {
            if (string.IsNullOrEmpty(IdTransacaoCancelar) || !IdTransacaoCancelar.IsHexadecimal() || IdTransacaoCancelar.Length != 24)
                AddNotification($"TransacaoCancelamentoTEF.IdTransacaoCancelar: Necessário informar o Id da Transação a ser cancelada na AMIPay ({PaySDKDicionario.IdInvalido})");

            base.ExecutaValidacoes();
        }
    }
}
