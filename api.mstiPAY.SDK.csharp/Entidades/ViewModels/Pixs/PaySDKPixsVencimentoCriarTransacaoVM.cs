using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix
{
    [JsonSchemaExtensionData("example",
    @"
    {
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""BancoBrasil"",
        ""DataVencimento"": ""2025-10-12"",
        ""ValidadeAposVencimento"": ""15"",
        ""SolicitacaoPagador"": ""Transação Pix Teste"",
        ""IdFatura"": ""ABCDEF12345"",
        ""ValorOriginal"": ""12345"",
        ""Multa"": {
            ""Tipo"": 2,
            ""Porcentagem"": ""500""
        },
        ""Juros"": {
            ""Tipo"": 2,
            ""Porcentagem"": ""500""
        },
        ""Abatimento"": {
            ""Tipo"": 2,
            ""Porcentagem"": ""500""
        },        
        ""Desconto"": {
            ""Tipo"": 2,
            ""DataExpiracao"": ""2025-11-01"",
            ""Porcentagem"": ""700""
        },
        ""SegundoDesconto"": {
            ""DataExpiracao"": ""2025-11-03"",
            ""Porcentagem"": ""600""
        },
        ""TerceiroDesconto"": {
            ""DataExpiracao"": ""2025-11-05"",
            ""Porcentagem"": ""500""
        },
        ""Pagador"": {
            ""TipoInscricao"": 2,
            ""NumeroInscricao"": ""05462662000105"",
            ""Nome"": ""Microsum Tecnologia LTDA"",
            ""Email"": ""emailcliente@gmail.com.br"",
            ""Endereco"": {
                ""Logradouro"": ""Avenida Dias Gomes"",
                ""Numero"": ""197"",
                ""Complemento"": ""Quadra 77"",
                ""Bairro"": ""Centro"",
                ""CidadeDescricao"": ""Goiania"",
                ""Cep"": ""77458000"",
                ""UFSigla"": ""GO""
            }
        },
        ""InformacoesAdicionais"": [
            {
                ""nome"": ""Teste"",
                ""valor"": ""Informação Adicional a ser apresentada ao pagador""
            }
        ]
    }
    ")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixsVencimentoCriarTransacaoVM : PaySDKPixsBaseCriarTransacaoVM
    {
        /// <summary>
        /// Data de vencimento da cobrança. A cobrança pode ser honrada até esse dia, inclusive, em qualquer horário do dia.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        [JsonProperty(Order =  1)]
        public string DataVencimento { get; set; }

        /// <summary>
        /// Trata-se da quantidade de dias corridos após DataVencimento, em que a cobrança poderá ser paga. 
        /// <para></para>
        /// Aplica-se este campo sobre o vencimento original da cobrança acrescentando-se o número de dias corridos nos quais 
        /// a cobrança ainda poderá ser paga, após vencida. 
        /// <para></para>
        /// Este valor não se sobrepõe à possibilidade de pagamento em data posterior ao vencimento original por força de lei. 
        /// <para></para>
        /// Nesse sentido, um vencimento determinado para um dia não útil deverá ser acatado no primeiro dia útil subsequente mesmo que exceda o número de dias definido neste campo.
        /// <para>- Obs.: Valor padrão = 30</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public string ValidadeAposVencimento { get; set; }

        /// <summary>
        /// Multa aplicada à cobrança
        /// </summary>
        [JsonProperty(Order = 3)]
        public PaySDKMultaShared Multa { get; set; }

        /// <summary>
        /// Juros aplicado à cobrança
        /// </summary>
        [JsonProperty(Order = 4)]
        public PaySDKJurosShared Juros { get; set; }

        /// <summary>
        /// Abatimento aplicado à cobrança
        /// </summary>
        [JsonProperty(Order = 5)]
        public PaySDKAbatimentoPix Abatimento { get; set; }

        /// <summary>
        /// Descontos aplicados à cobrança. (Primeiro Desconto)
        /// </summary>
        [JsonProperty(Order = 6)]
        public PaySDKDescontoPadraoShared Desconto { get; set; }

        /// <summary>
        /// Segundo desconto
        /// </summary>
        [JsonProperty(Order = 7)]
        public PaySDKDescontoBaseShared SegundoDesconto { get; set; }

        /// <summary>
        /// Terceiro desconto
        /// </summary>
        [JsonProperty(Order = 8)]
        public PaySDKDescontoBaseShared TerceiroDesconto { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes() { }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKAbatimentoPix
    {
        /// <summary>
        /// Tipo do abatimento aplicado.
        /// 
        /// <para>1 - Valor</para>
        /// <para>2 - Porcentagem</para>
        /// 
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }

        /// <summary>
        /// Definir uma porcentagem de abatimento >= 000 (dois últimos caracteres representam os centavos)
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Definir um valor de abatimento >= 000 (dois últimos caracteres representam os centavos)
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Valor{ get; set; }
    }
}
