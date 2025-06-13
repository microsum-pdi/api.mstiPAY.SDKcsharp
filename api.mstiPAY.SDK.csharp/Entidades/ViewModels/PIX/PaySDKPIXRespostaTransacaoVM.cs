using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.PIX
{
    public class PaySDKPIXRespostaTransacaoVM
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
        /// Tipo da Transação PIX
        /// 
        /// <para>Cob - Cobrança Imediata</para>
        /// <para>CobV - Cobrança com Vencimento</para>
        /// 
        /// </summary>
        [JsonProperty(Order = 3)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoTransacaoPIX TipoTransacaoPIX { get; set; }

        /// <summary>
        /// Status da Transação PIX:
        /// <para>1 - Ativa</para>
        /// <para>2 - Concluida</para>
        /// <para>3 - Removida_Recebedor</para>
        /// <para>4 - Removida_PSP</para>
        /// </summary>
        [BsonRepresentation(BsonType.String)]
        [JsonProperty(Order = 4)]
        public EPaySDKSituacaoTransacaoPIX Situacao { get; set; }

        /// <summary>
        /// Valor original da cobrança.
        /// </summary>
        [JsonProperty(Order = 5)]
        public string ValorOriginal { get; set; }

        /// <summary>
        /// Valor pago
        /// </summary>
        [JsonProperty(Order = 6)]
        public string ValorPago { get; set; }

        /// <summary>
        /// Data do Pagamento/Baixa da cobrança
        /// </summary>
        [JsonProperty(Order = 7)]
        public string DataPagamentoBaixa { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 8)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Os campos aninhados sob o identificador calendário organizam informações a respeito de controle de tempo da cobrança.
        /// </summary>
        [JsonProperty(Order = 9)]
        public PaySDKPIXCalendarioResposta Calendario { get; set; }

        /// <summary>
        /// Dados do Devedor da Transação
        /// </summary>
        [JsonProperty(Order = 10)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        /// <summary>
        /// Identificador da localização do payload.
        /// </summary>
        [JsonProperty(Order = 11)]
        public PaySDKPIXLocVM Loc { get; set; }

        /// <summary>
        /// Id da Transação PIX, utilizado para conciliação da transação nas APIs integradas.
        /// </summary>
        [JsonProperty(Order = 12)]
        public string TxId { get; set; }

        /// <summary>
        /// Localização do payload
        /// <para>Ex.: pix.example.com/qr/v2/2353c790eefb11eaadc10242ac120002</para>
        /// </summary>
        [JsonProperty(Order = 13)]
        public string Location { get; set; }

        /// <summary>
        /// Chave PIX/DICT do recebedor
        /// </summary>
        [JsonProperty(Order = 14)]
        public string Chave { get; set; }

        /// <summary>
        /// Conteúdo do QrCode da Cobrança
        /// </summary>
        [JsonProperty(Order = 15)]
        public string QrCodeEMV { get; set; }
    }

    public class PaySDKPIXCalendarioResposta
    {
        /// <summary>
        /// Indica o momento em que foi criada a cobrança.
        /// <para>Formato Cob: yyyy-MM-dd HH-mm-ss</para>
        /// <para>Formato CobV: yyyy-MM-dd</para>
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Criacao { get; set; }

        /// <summary>
        /// Momento de expiração da Transação PIX. (Formato: yyyy-MM-dd HH-mm-ss)
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Expiracao { get; set; }

        /// <summary>
        /// Data de vencimento da cobrança, para cobranças com vencimento.
        /// <para>(Formato: yyyy-MM-dd)</para>
        /// </summary>
        [JsonProperty(Order = 3)]
        public string DataVencimento { get; set; }

        /// <summary>
        /// Quantidade de dias corridos após calendario.dataDeVencimento, em que a cobrança poderá ser paga.
        /// </summary>
        [JsonProperty(Order = 4)]
        public int ValidadeAposVencimento { get; set; }
    }
}