using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixsRespostaTransacaoVM
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = 0)]
        [BsonIgnore]
        public string IdTransacao { get; set; }

        /// <summary>
        /// Ambiente da Transação: Homologação/Produção
        /// </summary>
        [JsonProperty(Order = 1)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Banco integrador da Transação
        /// </summary>
        [JsonProperty(Order = 2)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Tipo da Transação Pix
        /// 
        /// <para>Cob - Cobrança Imediata</para>
        /// <para>CobV - Cobrança com Vencimento</para>
        /// 
        /// </summary>
        [JsonProperty(Order = 3)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoTransacaoPIX TipoTransacaoPix { get; set; }

        /// <summary>
        /// Status da Transação Pix:
        /// <para>1 - Ativa</para>
        /// <para>2 - Concluida</para>
        /// <para>3 - CanceladaRecebedor</para>
        /// <para>4 - CanceladaPagador</para>
        /// </summary>
        [BsonRepresentation(BsonType.String)]
        [JsonProperty(Order = 4)]
        public EPaySDKSituacaoTransacaoPIX Situacao { get; set; }

        /// <summary>
        /// Indica o momento em que foi criada a cobrança.
        /// <para>Formato Cobrança Imediata: yyyy-MM-dd HH:mm:ss</para>
        /// <para>Formato Cobranaça com Vencimento: yyyy-MM-dd</para>
        /// </summary>
        [JsonProperty(Order = 5)]
        public string DataCriacao { get; set; }

        /// <summary>
        /// Momento de expiração da Transação Pix. (Formato: yyyy-MM-dd HH:mm:ss)
        /// <para>Obs.: Para Cobrança Pix Imediata.</para>
        /// </summary>
        [JsonProperty(Order = 6)]
        [BsonIgnoreIfNull]
        public string DataExpiracao { get; set; }

        /// <summary>
        /// Data de vencimento da cobrança, para cobranças com vencimento.
        /// <para>(Formato: yyyy-MM-dd)</para>
        /// <para>Obs.: Para Cobrança Pix com Vencimento.</para>
        /// </summary>
        [JsonProperty(Order = 7)]
        [BsonIgnoreIfNull]
        public string DataVencimento { get; set; }

        /// <summary>
        /// Quantidade de dias corridos após calendario.dataDeVencimento, em que a cobrança poderá ser paga.
        /// </summary>
        [JsonProperty(Order = 8)]
        [BsonIgnoreIfDefault]
        public int ValidadeAposVencimento { get; set; }

        /// <summary>
        /// Valor original da cobrança. (dois últimos caracteres representam os centavos) 
        /// </summary>
        [JsonProperty(Order = 9)]
        public string ValorOriginal { get; set; }

        /// <summary>
        /// Valor pago. (dois últimos caracteres representam os centavos) 
        /// </summary>
        [JsonProperty(Order = 10)]
        public string ValorPago { get; set; }

        /// <summary>
        /// Data do Pagamento/Baixa da cobrança
        /// </summary>
        [JsonProperty(Order = 11)]
        public string DataPagamentoBaixa { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 12)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Dados do Devedor da Transação
        /// </summary>
        [JsonProperty(Order = 13)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        /// <summary>
        /// Identificador da localização do payload.
        /// </summary>
        [JsonProperty(Order = 14)]
        [BsonIgnoreIfNull]
        public PaySDKPixLocVM Loc { get; set; }

        /// <summary>
        /// Id da Transação Pix, utilizado para conciliação da transação nas APIs integradas.
        /// </summary>
        [JsonProperty(Order = 15)]
        public string TxId { get; set; }

        /// <summary>
        /// Localização do payload
        /// <para>Ex.: pix.example.com/qr/v2/2353c790eefb11eaadc10242ac120002</para>
        /// </summary>
        [JsonProperty(Order = 16)]
        public string Location { get; set; }

        /// <summary>
        /// Conteúdo do QrCode da Cobrança
        /// </summary>
        [JsonProperty(Order = 17)]
        public string QrCodeEMV { get; set; }
    }
}