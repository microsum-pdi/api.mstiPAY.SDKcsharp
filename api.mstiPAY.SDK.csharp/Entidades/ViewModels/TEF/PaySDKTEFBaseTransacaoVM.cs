using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Extensions;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Resources;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Globalization;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    public class PaySDKTEFBaseTransacaoVM : PaySDKNotificavel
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

        public override void ExecutaValidacoes()
        {
            if (!Enum.IsDefined(typeof(EPaySDKFinanceira), Sistema)) 
                AddNotification("TransacaoTEF.Sistema: " + PaySDKDicionario.TransacaoTEFVM_Sistema);
            
            if (!Enum.IsDefined(typeof(EPaySDKTEFTipoOperacao), Tipo)) 
                AddNotification("TransacaoTEF.Tipo: " + PaySDKDicionario.TransacaoTEFVM_Tipo);
            
            if (!DateTime.TryParseExact(Data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                AddNotification("TransacaoTEF.Data: " + PaySDKDicionario.TransacaoTEFVM_Data);

            if (string.IsNullOrWhiteSpace(Valor) || !Valor.IsNumeric()) 
                AddNotification("TransacaoTEF.Valor: " + PaySDKDicionario.TransacaoTEFVM_Valor);
        }
    }
}
