using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Resources;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    [JsonSchemaExtensionData("example",
    @"{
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
    public class PaySDKTEFCriarTransacaoVM : PaySDKTEFBaseTransacaoVM
    {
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

        public override void ExecutaValidacoes()
        {
            if (!Enum.IsDefined(typeof(EPaySDKSituacaoTransacaoTEF), Situacao)) 
                AddNotification("TransacaoTEF.Situacao: " + PaySDKDicionario.TransacaoTEFVM_Situacao);

            if (string.IsNullOrWhiteSpace(IdFatura)) 
                AddNotification("TransacaoTEF.IdFatura: " + PaySDKDicionario.TransacaoTEFVM_IdFatura);

            base.ExecutaValidacoes();
        }
    }
}
