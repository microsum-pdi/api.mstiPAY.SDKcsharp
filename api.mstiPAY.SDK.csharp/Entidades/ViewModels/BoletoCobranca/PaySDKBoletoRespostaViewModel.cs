using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca.ConsultaBoletoAPIBancos;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NetBarcode;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca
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

        /// <summary>
        /// Número de identificação do boleto (correspondente ao SEU NÚMERO)
        /// </summary>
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

        /// <summary>
        /// Ambiente da transação
        /// </summary>
        [JsonProperty(Order = 1)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Situação do boleto
        /// </summary>
        [JsonProperty(Order = 2)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKSituacaoBoletoCobranca Situacao { get; set; }

        /// <summary>
        /// Banco no qual o boleto foi registrado
        /// </summary>
        [JsonProperty(Order = 3)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Data de emissão do boleto. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 4)]
        public string DataEmissao { get; set; }

        /// <summary>
        /// Data de vencimento do boleto. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 5)]
        public string DataVencimento { get; set; }

        /// <summary>
        /// Valor do boleto no registro.
        /// </summary>
        [JsonProperty(Order = 6)]
        public string ValorOriginal { get; set; }

        /// <summary>
        /// Valor pago.
        /// </summary>
        [JsonProperty(Order = 7)]
        public string ValorPago { get; set; }

        /// <summary>
        /// Data de pagamento ou baixa do boleto.
        /// </summary>
        [JsonProperty(Order = 8)]
        public string DataPagamentoBaixa { get; set; }

        /// <summary>
        /// Nosso número do boleto (identificador do boleto no banco)
        /// </summary>
        [JsonProperty(Order = 9)]
        public string Numero { get; set; }

        /// <summary>
        /// Número da carteira na qual o boleto foi registrado
        /// </summary>
        [JsonProperty(Order = 10)]
        public int NumeroCarteira { get; set; }

        /// <summary>
        /// Número de variação da carteira
        /// </summary>
        [JsonProperty(Order = 11)]
        public int NumeroVariacaoCarteira { get; set; }

        /// <summary>
        /// Código do cliente
        /// </summary>
        [JsonProperty(Order = 12)]
        public int CodigoCliente { get; set; }

        /// <summary>
        /// Linha digitável do boleto
        /// </summary>
        [JsonProperty(Order = 13)]
        public string LinhaDigitavel { get; set; }

        /// <summary>
        /// Código de barras numérico
        /// </summary>
        [JsonProperty(Order = 14)]
        public string CodigoBarraNumerico { get; set; }

        /// <summary>
        /// Número do contrato cobrança do beneficiário com o banco
        /// </summary>
        [JsonProperty(Order = 15)]
        public string NumeroContratoCobranca { get; set; }

        /// <summary>
        /// Instruções do beneficiário para o pagador
        /// </summary>
        [JsonProperty(Order = 16)]
        public string Instrucoes { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 17)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Dados do beneficiário (recebedor)
        /// </summary>
        [JsonProperty(Order = 18)]
        public BeneficiarioOutputViewModel Beneficiario { get; set; }

        /// <summary>
        /// Dados do pagador
        /// </summary>
        [JsonProperty(Order = 19)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        /// <summary>
        /// Dados do QRCode do boleto para pagamento via Pix
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKQrCodeOutputVM QrCode { get; set; }

        /// <summary>
        /// Dados de baixa do boleto retornados na consulta do título no Banco do Brasil
        /// </summary>
        [JsonProperty(Order = 21)]
        public PaySDKRespostaConsultaBoletoBancoBrasilVM DetalhePagamentoBaixaBancoBrasil { get; set; }

        /// <summary>
        /// Dados de baixa do boleto retornados na consulta do título no Bradesco
        /// </summary>
        [JsonProperty(Order = 22)]
        public PaySDKRespostaConsultaBoletoBradescoVM DetalhePagamentoBaixaBradesco { get; set; }

        /// <summary>
        /// Dados de baixa do boleto retornado na consulta do título no Sicoob
        /// </summary>
        [JsonProperty(Order = 23)]
        public PaySDKRespostaConsultaBoletoSicoobVM DetalhePagamentoBaixaSicoob { get; set; }

        /// <summary>
        /// Dados de baixa do boleto retornado na consulta do título no Sicredi
        /// </summary>
        [JsonProperty(Order = 24)]
        public PaySDKRespostaConsultaBoletoSicrediVM DetalhePagamentoBaixaSicredi { get; set; }

        /// <summary>
        /// Dados de baixa do boleto retornado na consulta do título no Santander
        /// </summary>
        [JsonProperty(Order = 25)]
        public PaySDKRespostaConsultaBoletoSantanderVM DetalhePagamentoBaixaSantander { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class BeneficiarioOutputViewModel
    {
        /// <summary>
        /// Agência do beneficiário
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Agencia { get; set; }

        /// <summary>
        /// Conta corrente do beneficiário
        /// </summary>
        [JsonProperty(Order = 2)]
        public string ContaCorrente { get; set; }

        /// <summary>
        /// Indicador de comprovação do beneficiário
        /// </summary>
        [JsonProperty(Order = 3)]
        public string IndicadorComprovacao { get; set; }

        /// <summary>
        /// Nome do beneficiário
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Nome { get; set; }

        /// <summary>
        /// Tipo de inscrição do beneficiário (CPF ou CNPJ)
        /// </summary>
        [JsonProperty(Order = 5)]
        public string TipoInscricao { get; set; }

        /// <summary>
        /// Número da inscrição do beneficiário (CPF/CNPJ)
        /// </summary>
        [JsonProperty(Order = 6)]
        public string NumeroInscricao { get; set; }

        /// <summary>
        /// Endereço do beneficiário
        /// </summary>
        [JsonProperty(Order = 7)]
        public PaySDKEnderecoSharedVM Endereco { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKQrCodeOutputVM
    {
        /// <summary>
        /// Url do QRCode Pix
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Url { get; set; }

        /// <summary>
        /// TxId do QRCode Pix
        /// </summary>
        [JsonProperty(Order = 2)]
        public string TxId { get; set; }

        /// <summary>
        /// Código EMV do QRCode
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Emv { get; set; }
    }
}