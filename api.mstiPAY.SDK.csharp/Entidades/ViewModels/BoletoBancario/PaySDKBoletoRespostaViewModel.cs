using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario.ConsultaBoletoAPIBancos;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NetBarcode;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoRespostaViewModel
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = -1)]
        [BsonIgnore]
        public string IdTransacao { get; set; }

        [JsonProperty(Order = 0)]
        public string NumeroTituloBeneficiario { get; set; }

        [IgnoreDataMember]
        [ComVisible(false)]
        public string CodigoBarrasB64
        {
            get
            {
                var barcode = new Barcode(CodigoBarraNumerico, false, 600, 70);
                return barcode.GetBase64Image();
            }
        }

        [JsonProperty(Order = 1)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        [JsonProperty(Order = 2)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKSituacaoBoletoCobranca Situacao { get; set; }

        [JsonProperty(Order = 3)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Data de emissão do boleto (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 4)]
        public string DataEmissao { get; set; }

        /// <summary>
        /// Data de vencimento do boleto (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 5)]
        public string DataVencimento { get; set; }

        [JsonProperty(Order = 6)]
        public string ValorOriginal { get; set; }

        [JsonProperty(Order = 7)]
        public string ValorPago { get; set; }

        [JsonProperty(Order = 8)]
        public string DataPagamentoBaixa { get; set; }

        [JsonProperty(Order = 9)]
        public string Numero { get; set; }

        [JsonProperty(Order = 10)]
        public int NumeroCarteira { get; set; }

        [JsonProperty(Order = 11)]
        public int NumeroVariacaoCarteira { get; set; }

        [JsonProperty(Order = 12)]
        public int CodigoCliente { get; set; }

        [JsonProperty(Order = 13)]
        public string LinhaDigitavel { get; set; }

        [JsonProperty(Order = 14)]
        public string CodigoBarraNumerico { get; set; }

        [JsonProperty(Order = 15)]
        public string NumeroContratoCobranca { get; set; }

        [JsonProperty(Order = 16)]
        public string Instrucoes { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 17)]
        public string IdFatura { get; set; }

        [JsonProperty(Order = 18)]
        public BeneficiarioOutputViewModel Beneficiario { get; set; }

        [JsonProperty(Order = 19)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        [JsonProperty(Order = 20)]
        public PaySDKQrCodeOutputVM QrCode { get; set; }

        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Banco do Brasil
        /// </summary>
        [JsonProperty(Order = 21)]
        public PaySDKRespostaConsultaBoletoBancoBrasilVM DetalhePagamentoBaixaBancoBrasil { get; set; }

        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Bradesco
        /// </summary>
        [JsonProperty(Order = 22)]
        public PaySDKRespostaConsultaBoletoBradescoVM DetalhePagamentoBaixaBradesco { get; set; }

        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Sicoob
        /// </summary>
        [JsonProperty(Order = 23)]
        public PaySDKRespostaConsultaBoletoSicoobVM DetalhePagamentoBaixaSicoob { get; set; }
        
        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Sicredi
        /// </summary>
        [JsonProperty(Order = 24)]
        public PaySDKRespostaConsultaBoletoSicrediVM DetalhePagamentoBaixaSicredi { get; set; }

        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Santander
        /// </summary>
        [JsonProperty(Order = 25)]
        public PaySDKRespostaConsultaBoletoSantanderVM DetalhePagamentoBaixaSantander { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class BeneficiarioOutputViewModel
    {
        [JsonProperty(Order = 1)]
        public string Agencia { get; set; }

        [JsonProperty(Order = 2)]
        public string ContaCorrente { get; set; }

        [JsonProperty(Order = 3)]
        public string IndicadorComprovacao { get; set; }

        [JsonProperty(Order = 4)]
        public string Nome { get; set; }

        [JsonProperty(Order = 5)]
        public string TipoInscricao { get; set; }

        [JsonProperty(Order = 6)]
        public string NumeroInscricao { get; set; }

        [JsonProperty(Order = 7)]
        public PaySDKEnderecoSharedVM Endereco { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKQrCodeOutputVM
    {
        [JsonProperty(Order = 1)]
        public string Url { get; set; }

        [JsonProperty(Order = 2)]
        public string TxId { get; set; }

        [JsonProperty(Order = 3)]
        public string Emv { get; set; }
    }
}