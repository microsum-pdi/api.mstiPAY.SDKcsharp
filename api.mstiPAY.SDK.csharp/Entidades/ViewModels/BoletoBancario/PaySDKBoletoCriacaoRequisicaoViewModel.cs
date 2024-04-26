using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    [JsonSchemaExtensionData("example",
        @"{
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""BancoBrasil"",
        ""DataEmissao"": ""2023-09-28"",
        ""DataVencimento"": ""2023-11-15"",
        ""ValorOriginal"": 12345,
        ""ValorAbatimento"": 1234,
        ""QuantidadeDiasProtesto"": 0,
        ""QuantidadeDiasNegativacao"": 0,
        ""IndicadorAceiteTituloVencido"": ""S"",
        ""NumeroDiasLimiteRecebimento"": 0,
        ""CodigoAceite"": ""A"",
        ""IndicadorPermissaoRecebimentoParcial"": ""N"",
        ""NumeroTituloBeneficiario"": ""11PL39321422847"",
        ""CampoUtilizacaoBeneficiario"": ""TESTE"",
        ""NumeroTituloCliente"": """",
        ""MensagemBloquetoOcorrencia"": ""Texto livre beneficiário para ser impresso no boleto"",
        ""Desconto"": {
            ""Tipo"": 2,
            ""DataExpiracao"": ""2023-10-15"",
            ""Porcentagem"": 700
        },
        ""SegundoDesconto"": {
            ""DataExpiracao"": ""2023-10-20"",
            ""Porcentagem"": ""600""
        },
        ""TerceiroDesconto"": {
            ""DataExpiracao"": ""2023-10-30"",
            ""Porcentagem"": ""500""
        },
        ""JurosMora"": {
            ""Tipo"": 2,
            ""Porcentagem"": ""500""
        },
        ""Multa"": {
            ""Tipo"": 2,
            ""Data"": ""2023-11-16"",
            ""Porcentagem"": ""500""
        },
        ""IdFatura"": ""Numero_Da_Fatura"",
        ""Pagador"": {
            ""TipoInscricao"": 1,
            ""NumeroInscricao"": ""96050176876"",
            ""Nome"": ""VALERIO DE AGUIAR ZORZATO"",
            ""Endereco"": ""Avenida Dias Gomes 1970"",
            ""Cep"": ""77458000"",
            ""Cidade"": ""Sucupira"",
            ""Bairro"": ""Centro"",
            ""Uf"": ""TO"",
            ""Telefone"": ""63987654321""
        },
        ""BeneficiarioFinal"": {
            ""TipoInscricao"": 2,
            ""NumeroInscricao"": ""98959112000179"",
            ""Nome"": ""Dirceu Borboleta""
        },
        ""IndicadorPix"": ""S""
        }"
    )]
    public class PaySDKBoletoCriacaoRequisicaoViewModel : PaySDKBoletoRequisicaoViewModel
    {
        
    }
}