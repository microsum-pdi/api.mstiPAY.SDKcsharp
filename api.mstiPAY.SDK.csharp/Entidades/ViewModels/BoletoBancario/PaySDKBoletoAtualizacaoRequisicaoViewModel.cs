using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
    @"{
        ""IdTransacao"": ""61fa98432551a6a5cac06640"",
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""BancoBrasil"",
        ""DataEmissao"": ""2021-12-03"",
        ""DataVencimento"": ""2022-01-03"",
        ""ValorOriginal"": 12345,
        ""ValorAbatimento"": 1234,
        ""QuantidadeDiasProtesto"": 5,
        ""QuantidadeDiasNegativacao"": 5,
        ""IndicadorAceiteTituloVencido"": ""S"",
        ""NumeroDiasLimiteRecebimento"": 0,
        ""CodigoAceite"": ""A"",
        ""IndicadorPermissaoRecebimentoParcial"": ""N"",
        ""NumeroTituloBeneficiario"": ""11PL39321422847"",
        ""CampoUtilizacaoBeneficiario"": ""TESTE"",
        ""NumeroTituloCliente"": ""00031285572119120098"",
        ""MensagemBloquetoOcorrencia"": ""Texto livre beneficiário para ser impresso no boleto"",
        ""indicadorNovaDataVencimento"": ""N"",
        ""IndicadorAtribuirDesconto"": ""S"",
        ""IndicadorAlterarDesconto"": ""S"",
        ""IndicadorAlterarDataDesconto"": ""S"",
        ""IndicadorProtestar"": ""S"",
        ""IndicadorSustacaoProtesto"": ""S"",
        ""IndicadorCancelarProtesto"": ""S"",
        ""IndicadorIncluirAbatimento"": ""S"",
        ""IndicadorAlterarAbatimento"": ""S"",
        ""IndicadorCobrarJuros"": ""S"",
        ""IndicadorDispensarJuros"": ""S"",
        ""IndicadorCobrarMulta"": ""S"",
        ""IndicadorDispensarMulta"": ""S"",
        ""IndicadorNegativar"": ""S"",
        ""IndicadorAlterarSeuNumero"": ""S"",
        ""IndicadorAlterarEnderecoPagador"": ""S"",
        ""IndicadorAlterarPrazoBoletoVencido"": ""S"",
        ""Desconto"": {
            ""Tipo"": 2,
            ""DataExpiracao"": ""2021-12-25"",
            ""Porcentagem"": 700
        },
        ""SegundoDesconto"": {
            ""DataExpiracao"": ""2021-12-20"",
            ""Porcentagem"": ""600""
        },
        ""TerceiroDesconto"": {
            ""DataExpiracao"": ""2021-12-30"",
            ""Porcentagem"": ""500""
        },
        ""JurosMora"": {
            ""Tipo"": 2,
            ""Porcentagem"": ""500""
        },
        ""Multa"": {
            ""Tipo"": 2,
            ""Data"": ""2022-01-05"",
            ""Porcentagem"": ""500""
        },
        ""Pagador"": {
            ""TipoInscricao"": 1,
            ""NumeroInscricao"": ""96050176876"",
            ""Nome"": ""VALERIO DE AGUIAR ZORZATO"",
            ""Telefone"": ""63987654321"",
            ""Email"": ""emailcliente@gmail.com.br"",
            ""Endereco"": {
                ""Logradouro"": ""Avenida Dias Gomes"",
                ""Numero"": ""197"",
                ""Complemento"": ""Quadra 77"",
                ""Bairro"": ""Centro"",
                ""CidadeCodigo"": ""5208707"",
                ""CidadeDescricao"": ""Goiania"",
                ""UFDescricao"": ""Goiás"",
                ""UFCodigo"": ""5208905"",
                ""Cep"": ""77458000"",
                ""PaisCodigo"": ""1058"",
                ""PaisDescricao"": ""Brasil"",
                ""UFSigla"": ""GO""
            }
        },
        ""BeneficiarioFinal"": {
            ""TipoInscricao"": 2,
            ""NumeroInscricao"": ""98959112000179"",
            ""Nome"": ""Dirceu Borboleta""
        },
        ""IndicadorPix"": ""S""
        }
    ")]
    public class PaySDKBoletoAtualizacaoRequisicaoViewModel : PaySDKBoletoRequisicaoViewModel
    {
        /// <summary> 
        /// Número unico da transação gerado pela API
        /// </summary> 
        public string IdTransacao { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar a data de vencimento. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorNovaDataVencimento { get; set; }

        /// <summary> 
        /// Indica a intenção de atribuir desconto ao boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAtribuirDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar desconto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary>       
        public string IndicadorAlterarDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar a data do desconto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarDataDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de protestar o boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorProtestar { get; set; }

        /// <summary> 
        /// Indica a intenção de sustar/cancelar um comando de protesto do boleto que já tenha sido processado pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorSustacaoProtesto { get; set; }

        /// <summary> 
        /// Deve ser utilizada para cancelar uma instrução de protesto enviada ao Banco na mesma data ou que ainda não tenha sido processada pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCancelarProtesto { get; set; }

        /// <summary> 
        /// . 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorIncluirAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de incluir abatimento no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de cobrar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCobrarJuros { get; set; }

        /// <summary> 
        /// Indica a intenção de dispensar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorDispensarJuros { get; set; }

        /// <summary> 
        /// Indica a intenção de cobrar multa no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCobrarMulta { get; set; }

        /// <summary> 
        /// Indica a intenção de dispensar cobrança de multa no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorDispensarMulta { get; set; }

        /// <summary> 
        /// Indica a intenção de negativar ou cancelar negativação boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorNegativar { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar Seu Numero no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarSeuNumero { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar endereço do Pagador no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarEnderecoPagador { get; set; }

        /// <summary> 
        /// Indica a intenção de prazo de aceite de boleto vencido. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarPrazoBoletoVencido { get; set; }
    }
}