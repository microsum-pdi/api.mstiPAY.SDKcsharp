using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Extensions;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Resources;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using NJsonSchema.Annotations;
using System;
using System.Globalization;
using System.Runtime.InteropServices;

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
    public class PaySDKTEFCriarTransacaoVM : PaySDKNotificavel
    {
        /// <summary>
        /// Ambiente da Transação: Homologação/Produção
        /// </summary>
        [JsonProperty(Order = 1)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// SISTEMA a ser utilizada: Elgin, PayGo
        /// </summary>
        [JsonProperty(Order = 2)]
        [JsonConverter(typeof(StringEnumConverter))]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKFinanceira Sistema { get; set; }

        /// <summary>
        /// Tipo da Operação
        /// </summary>
        [JsonProperty(Order = 3)]
        [JsonConverter(typeof(StringEnumConverter))]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTEFTipoOperacao Tipo { get; set; }

        /// <summary>
        /// Situação da transação
        /// </summary>
        [JsonProperty(Order = 4)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKSituacaoTransacaoTEF Situacao { get; set; }

        /// <summary>
        /// Data da Transação (formato "yyyy-MM-dd")
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Data { get; set; }

        /// <summary>
        /// Valor da Transação (dois últimos caracteres representam os centavos) 
        /// </summary>
        [JsonProperty(Order = 6)]
        public string Valor { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 7)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Código do estabelecimento na operadora
        /// </summary>
        [JsonProperty(Order = 8)]
        public string Estabelecimento { get; set; }

        /// <summary>
        /// Número do Terminal registrado na operadora
        /// </summary>
        [JsonProperty(Order = 9)]
        public string Terminal { get; set; }

        /// <summary>
        /// Nome da rede
        /// </summary>
        [JsonProperty(Order = 10)]
        public string Operadora { get; set; }

        /// <summary>
        /// (Nome do Cartão/Serviço)
        /// </summary>
        [JsonProperty(Order = 11)]
        public string Bandeira { get; set; }

        /// <summary>
        /// NSU da operação
        /// </summary>
        [JsonProperty(Order = 12)]
        public string NSU { get; set; }

        /// <summary>
        /// <para>Forma de pagamento da Transação TEF.</para>
        /// <para>No TEF Elgin:</para>
        /// - A Vista <br/>
        /// - Parcelado<br/>
        /// - Pre-Datado<br/>
        /// </summary>
        [JsonProperty(Order = 13)]
        public string FormaPagamento { get; set; }

        /// <summary>
        /// <para>Tipo do Parcelamento.</para>
        /// <para>No TEF Elgin, corresponde ao campo 'TipoFinanciamento':</para>
        /// - Estabelecimento<br/>
        /// - Administradora<br/>
        /// <para>(Aplica-se somente quando 'FormaPagamento' = 'Parcelado')</para>
        /// </summary>
        [JsonProperty(Order = 14)]
        public string TipoParcelamento { get; set; }

        /// <summary>
        /// Quantidade de parcelas
        /// </summary>
        [JsonProperty(Order = 15)]
        public string Parcelas { get; set; }

        /// <summary>
        /// Número da autorização retornado pela operadora
        /// </summary>
        [JsonProperty(Order = 16)]
        public string Autorizacao { get; set; }

        /// <summary>
        /// Utilizado para mensagens de erro ou sucesso da operacao
        /// </summary>
        [JsonProperty(Order = 17)]
        public string Mensagem { get; set; }

        /// <summary>
        /// Comprovante do cliente retornado no serviço de reimpressão
        /// </summary>
        [JsonProperty(Order = 18)]
        public string ComprovanteDoCliente { get; set; }

        /// <summary>
        /// Comprovante do cliente retornado no serviço de reimpressão
        /// </summary>
        [JsonProperty(Order = 19)]
        public string ComprovanteDaLoja { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            if (!Enum.IsDefined(typeof(EPaySDKFinanceira), Sistema))
                AddNotification("TransacaoTEF.Sistema: " + PaySDKDicionario.TransacaoTEFVM_Sistema);

            if (!Enum.IsDefined(typeof(EPaySDKTEFTipoOperacao), Tipo) || Tipo == EPaySDKTEFTipoOperacao.Todas)
                AddNotification("TransacaoTEF.Tipo: " + PaySDKDicionario.TransacaoTEFVM_Tipo);

            if (!Enum.IsDefined(typeof(EPaySDKSituacaoTransacaoTEF), Situacao) || Situacao == EPaySDKSituacaoTransacaoTEF.Todas)
                AddNotification("TransacaoTEF.Situacao: " + PaySDKDicionario.TransacaoTEFVM_Situacao);

            if (!DateTime.TryParseExact(Data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                AddNotification("TransacaoTEF.Data: " + PaySDKDicionario.TransacaoTEFVM_Data);

            if (string.IsNullOrWhiteSpace(Valor) || !Valor.IsNumeric())
                AddNotification("TransacaoTEF.Valor: " + PaySDKDicionario.TransacaoTEFVM_Valor);

            if (string.IsNullOrWhiteSpace(IdFatura))
                AddNotification("TransacaoTEF.IdFatura: " + PaySDKDicionario.TransacaoTEFVM_IdFatura);
        }
    }
}
