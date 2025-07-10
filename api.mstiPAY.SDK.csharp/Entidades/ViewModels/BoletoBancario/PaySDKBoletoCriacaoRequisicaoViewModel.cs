using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
    @"
    {
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""Santander"",
        ""DataEmissao"": ""2025-02-17"",
        ""DataVencimento"": ""2025-03-17"",
        ""ValorOriginal"": 12345,
        ""ValorAbatimento"": 1234,
        ""IndicadorAceiteTituloVencido"": ""S"",
        ""NumeroDiasLimiteRecebimento"": 0,
        ""CodigoAceite"": ""A"",
        ""NumeroTituloBeneficiario"": ""23568451"",
        ""CampoUtilizacaoBeneficiario"": ""TESTE"",
        ""MensagemBloquetoOcorrencia"": ""Texto livre beneficiário para ser impresso no boleto"",
        ""Desconto"": {
            ""Tipo"": 2,
            ""DataExpiracao"": ""2025-03-01"",
            ""Porcentagem"": ""700""
        },
        ""SegundoDesconto"": {
            ""DataExpiracao"": ""2025-03-03"",
            ""Porcentagem"": ""600""
        },
        ""TerceiroDesconto"": {
            ""DataExpiracao"": ""2025-03-05"",
            ""Porcentagem"": ""500""
        },
        ""JurosMora"": {
            ""Tipo"": 2,
            ""Data"": ""2025-03-20"",
            ""Porcentagem"": ""500""
        },
        ""Multa"": {
            ""Tipo"": 2,
            ""Data"": ""2025-03-20"",
            ""Porcentagem"": ""500""
        },
        ""Bonificacao"": {
            ""Valor"": ""500"",
            ""Data"": ""2023-11-16""
        },
        ""PagamentoParcial"": {
            ""IndicadorPagamentoParcial"": ""S"",
            ""QuantidadePagamentosParciais"": 3,
            ""TipoPagamentoParcial"": 1,
            ""MinimoPagamentoParcial"": ""3000"",
            ""MaximoPagamentoParcialBoleto"": ""3000""
        },
        ""IdFatura"": ""65461532"",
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
                ""CidadeDescricao"": ""Goiania"",
                ""Cep"": ""77458000"",
                ""PaisDescricao"": ""Brasil"",
                ""UFSigla"": ""GO""
            }
        },
        ""BeneficiarioFinal"": {
            ""TipoInscricao"": ""2"",
            ""NumeroInscricao"": ""44019356000142"",
            ""Nome"": ""Dirceu Borboleta""
        },
        ""IndicadorPix"": ""S""
    }
    ")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoCriacaoRequisicaoViewModel : PaySDKBoletoRequisicaoViewModel
    {
        
    }
}