using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
    @"
    {
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""Bradesco"",
        ""DataEmissao"": ""2025-02-17"",
        ""DataVencimento"": ""2025-03-17"",
        ""ValorOriginal"": 12345,
        ""ValorAbatimento"": 1234,
        ""IOF"": 0,
        ""QuantidadeDiasProtesto"": 0,
        ""QuantidadeDiasNegativacao"": 0,
        ""IndicadorAceiteTituloVencido"": ""S"",
        ""NumeroDiasLimiteRecebimento"": 0,
        ""CodigoAceite"": ""A"",
        ""IndicadorPermissaoRecebimentoParcial"": ""N"",
        ""NumeroTituloBeneficiario"": ""11PL39321422847"",
        ""CampoUtilizacaoBeneficiario"": ""TESTE"",
        ""NumeroTituloCliente"": ""465465432"",
        ""MensagemBloquetoOcorrencia"": ""Texto livre beneficiário para ser impresso no boleto"",
        ""Desconto"": {
            ""Tipo"": 2,
            ""DataExpiracao"": ""2025-03-01"",
            ""Porcentagem"": 700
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
        ""SacadorAvalista"": {
            ""TipoInscricao"": 1,
            ""NumeroInscricao"": ""96050176876"",
            ""Nome"": ""VALERIA DE AGUIAR ZORZATO"",
            ""Telefone"": ""63987654321"",
            ""Email"": ""emailavalista@gmail.com.br"",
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
            ""NumeroInscricao"": ""31759488000055"",
            ""Nome"": ""Dirceu Borboleta""
        },
        ""IndicadorPix"": ""S""
        }
    ")]
    public class PaySDKBoletoCriacaoRequisicaoViewModel : PaySDKBoletoRequisicaoViewModel
    {
        
    }
}