using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoBancoBrasilRespostaViewModel
    {
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }


        [JsonProperty(Order = 2)]
        public EPaySDKSituacaoBoletoCobranca Situacao { get; set; }

        [JsonProperty(Order = 3)]
        public EPaySDKBancoBoleto Banco { get; set; }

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

        [JsonProperty(Order = 17)]
        public RespostaRegistroBoletoBeneficiarioBancoBrasilOutputVM Beneficiario { get; set; }

        [JsonProperty(Order = 18)]
        public PaySDKBoletoPagador Pagador { get; set; }

        [JsonProperty(Order = 19)]
        public RespostaRegistroBoletoQrCodeBancoBrasilOutputVM QrCode { get; set; }

        /// <summary>
        /// Detalhamento de ações específicas para boletos de cobrança do Banco do Brasil
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKRespostaConsultaBoletoCobrancaBancoBrasilViewModel DetalhePagamentoBaixaBancoBrasil { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 21)]
        public string IdFatura { get; set; }

        public class RespostaRegistroBoletoBeneficiarioBancoBrasilOutputVM
        {
            [JsonProperty(Order = 1)]
            public int Agencia { get; set; }

            [JsonProperty(Order = 2)]
            public int ContaCorrente { get; set; }

            [JsonProperty(Order = 3)]
            public int TipoEndereco { get; set; }

            [JsonProperty(Order = 4)]
            public string Logradouro { get; set; }

            [JsonProperty(Order = 5)]
            public string Bairro { get; set; }

            [JsonProperty(Order = 6)]
            public string Cidade { get; set; }

            [JsonProperty(Order = 7)]
            public int CodigoCidade { get; set; }

            [JsonProperty(Order = 8)]
            public string Uf { get; set; }

            [JsonProperty(Order = 9)]
            public int Cep { get; set; }

            [JsonProperty(Order = 10)]
            public string IndicadorComprovacao { get; set; }

            [JsonProperty(Order = 11)]
            public string Nome { get; set; }

            [JsonProperty(Order = 12)]
            public int TipoInscricao { get; set; }

            [JsonProperty(Order = 3)]
            public string NumeroInscricao { get; set; }
        }

        public class RespostaRegistroBoletoQrCodeBancoBrasilOutputVM
        {
            [JsonProperty(Order = 1)]
            public string Url { get; set; }

            [JsonProperty(Order = 2)]
            public string TxId { get; set; }

            [JsonProperty(Order = 3)]
            public string Emv { get; set; }
        }
    }
}