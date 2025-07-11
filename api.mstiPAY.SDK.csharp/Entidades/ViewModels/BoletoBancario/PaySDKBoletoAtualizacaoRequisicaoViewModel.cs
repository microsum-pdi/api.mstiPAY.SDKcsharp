using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
@"{
    ""IdTransacao"": ""67caf7e7ee474d31b1b8f713"",
    ""Banco"": ""Santander"",
    ""DataVencimento"": ""2025-07-20"",
    ""ValorOriginal"": 12345,
    ""ValorAbatimento"": 1234,
    ""QuantidadeDiasProtesto"": 0,
    ""QuantidadeDiasNegativacao"": 0,
    ""NumeroDiasLimiteRecebimento"": 0,
    ""NumeroTituloBeneficiario"": ""23568451"",
    ""IndicadorNovaDataVencimento"": ""S"",
    ""IndicadorAlterarValorOriginal"": ""S"",
    ""IndicadorAtribuirDesconto"": ""N"",
    ""IndicadorAlterarDesconto"": ""S"",
    ""IndicadorAlterarDataDesconto"": ""S"",
    ""IndicadorAlterarDecursoDePrazo"": ""S"",
    ""IndicadorAlterarDataDeProtesto"": ""S"",
    ""IndicadorProtestar"": ""N"",
    ""IndicadorSustacaoProtesto"": ""N"",
    ""IndicadorCancelarProtesto"": ""N"",
    ""IndicadorIncluirAbatimento"": ""S"",
    ""IndicadorAlterarAbatimento"": ""S"",
    ""IndicadorAlterarJuros"": ""S"",
    ""IndicadorDispensarJuros"": ""S"",
    ""IndicadorDispensarMulta"": ""S"",
    ""IndicadorAlterarMulta"": ""S"",
    ""IndicadorNegativar"": ""N"",
    ""IndicadorAlterarSeuNumero"": ""S"",
    ""IndicadorAlterarEnderecoPagador"": ""S"",
    ""IndicadorAlterarPrazoBoletoVencido"": ""S"",
    ""IndicadorAlterarRecebimentoPix"": ""S"",
    ""Desconto"": {
      ""Tipo"": 2,
      ""DataExpiracao"": ""2025-04-07"",
      ""Porcentagem"": ""700""
    },
    ""SegundoDesconto"": {
      ""DataExpiracao"": ""2025-04-09"",
      ""Porcentagem"": ""600""
    },
    ""TerceiroDesconto"": {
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
      ""Nome"": ""VALERIO DE AGUIAR ZORZATO"",
      ""Email"": ""emailcliente@gmail.com.br"",
      ""Endereco"": {
        ""Logradouro"": ""Avenida Dias Gomes"",
        ""Bairro"": ""Centro"",
        ""CidadeDescricao"": ""Goiania"",
        ""Cep"": ""74475500"",
        ""UFSigla"": ""GO""
      }
    },
    ""IndicadorPix"": ""S""
}
")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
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
        /// SICOOB / SANTANDER: Indica a intenção de alterar o valor original do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarValorOriginal { get; set; }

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
        /// No Banco do Brasil, Indica a intenção de negativar ou cancelar negativação boleto. 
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

        /// <summary>
        /// No Sicoob, indica a intenção de alterar o recebimento com PIX do boleto
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary>
        public string IndicadorAlterarRecebimentoPix { get; set; }
    }
}