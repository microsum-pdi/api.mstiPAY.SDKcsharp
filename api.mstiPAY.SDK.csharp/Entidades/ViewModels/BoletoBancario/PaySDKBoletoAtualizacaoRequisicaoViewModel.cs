using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
    @"{
        ""IdTransacao"": ""67caf7e7ee474d31b1b8f713"",
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""Bradesco"",
        ""DataEmissao"": ""2021-12-03"",
        ""DataVencimento"": ""2025-05-07"",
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
        ""IndicadorNovaDataVencimento"": ""S"",
        ""IndicadorAtribuirDesconto"": ""S"",
        ""IndicadorAlterarDesconto"": ""S"",
        ""IndicadorAlterarDataDesconto"": ""S"",
        ""IndicadorAlterarDecursoDePrazo"": ""S"",
        ""IndicadorAlterarDataDeProtesto"": ""S"",
        ""IndicadorProtestar"": ""S"",
        ""IndicadorSustacaoProtesto"": ""S"",
        ""IndicadorCancelarProtesto"": ""S"",
        ""IndicadorAlterarDecursoDePrazo"": ""S"",
        ""IndicadorIncluirAbatimento"": ""S"",
        ""IndicadorAlterarAbatimento"": ""S"",
        ""IndicadorAlterarJuros"": ""S"",
        ""IndicadorDispensarJuros"": ""S"",
        ""IndicadorDispensarMulta"": ""S"",
        ""IndicadorAlterarMulta"": ""S"",
        ""IndicadorNegativar"": ""S"",
        ""IndicadorAlterarSeuNumero"": ""S"",
        ""IndicadorAlterarEnderecoPagador"": ""S"",
        ""IndicadorAlterarPrazoBoletoVencido"": ""S"",
        ""Desconto"": {
          ""Tipo"": 2,
          ""DataExpiracao"": ""2025-04-07"",
          ""Porcentagem"": ""700""
        },
        ""SegundoDesconto"": {
          ""Tipo"": 2,
          ""DataExpiracao"": ""2025-04-09"",
          ""Porcentagem"": ""600""
        },
        ""TerceiroDesconto"": {
          ""Tipo"": 2,
          ""DataExpiracao"": ""2025-04-11"",
          ""Porcentagem"": ""500""
        },
        ""JurosMora"": {
          ""Tipo"": 2,
          ""Data"": ""2025-06-07"",
          ""Porcentagem"": ""500""
        },
        ""Multa"": {
          ""Tipo"": 2,
          ""Data"": ""2025-06-07"",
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
        /// No Banco Do Brasil, Indica a intenção de alterar a data do desconto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarDataDesconto { get; set; }

        /// <summary> 
        /// No Bradesco, Indica a intenção de alterar a data de Protesto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarDataDeProtesto{ get; set; }

        /// <summary> 
        /// No Banco do Brasil, Indica a intenção de protestar o boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorProtestar { get; set; }

        /// <summary> 
        /// No Banco do Brasil, Indica a intenção de sustar/cancelar um comando de protesto do boleto que já tenha sido processado pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorSustacaoProtesto { get; set; }

        /// <summary> 
        /// No Banco do Brasil, Deve ser utilizada para cancelar uma instrução de protesto enviada ao Banco na mesma data ou que ainda não tenha sido processada pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCancelarProtesto { get; set; }

        /// <summary> 
        /// No Bradesco, Indica a intenção de alterar a quantidade de dias para Decurso de Prazo do Boleto
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarDecursoDePrazo { get; set; }

        /// <summary> 
        /// Indica a intenção de incluir abatimento no boleto.
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorIncluirAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar o abatimento do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de Cobrar/Alterar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarJuros { get; set; }

        /// <summary> 
        /// No Banco do Brasil, Indica a intenção de dispensar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorDispensarJuros { get; set; }

        /// <summary> 
        /// Indica a intenção de Cobrar/Alterar multa no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarMulta { get; set; }

        /// <summary> 
        /// No Banco do Brasil, Indica a intenção de dispensar cobrança de multa no boleto. 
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
        /// No Banco do Brasil, Indica a intenção de prazo de aceite de boleto vencido. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarPrazoBoletoVencido { get; set; }
    }
}