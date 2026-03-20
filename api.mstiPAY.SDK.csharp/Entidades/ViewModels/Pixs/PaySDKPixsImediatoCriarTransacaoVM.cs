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
        ""Expiracao"": 3600,
        ""SolicitacaoPagador"": ""Transação Pix Teste"",
        ""IdFatura"": ""ABCDEF12345"",
        ""ValorOriginal"": ""12345"",
        ""Pagador"": {
            ""TipoInscricao"": 2,
            ""NumeroInscricao"": ""05462662000105"",
            ""Nome"": ""Microsum Tecnologia LTDA""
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
    public class PaySDKPixsImediatoCriarTransacaoVM : PaySDKPixsBaseCriarTransacaoVM
    {
        /// <summary>
        /// Tempo de vida da cobrança imediata, especificado em segundos a partir da data de criação.
        /// <para>- Valor padrão: 86400 -> 24 Horas</para>
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Expiracao { get; set; }

        /// <summary>
        /// Trata-se de um campo que determina se o valor final do documento pode ser alterado pelo pagador. 
        /// <para></para>
        /// Na ausência desse campo, assume-se que não se pode alterar o valor do documento de cobrança, ou seja, assume-se o valor 0. 
        /// <para></para>
        /// Se o campo estiver presente e com valor 1, então está determinado que o valor final da cobrança pode ter seu valor alterado pelo pagador.
        /// <para></para>
        /// Valores:
        /// <para></para>
        /// 0 - Pagador não pode alterar o valor. (Padrão)
        /// <para></para>
        /// 1 - Pagador pode alterar o valor.
        /// </summary>
        [JsonProperty(Order = 3)]
        public int ModalidadeAlteracao { get; set; }

        /// <summary>
        /// ***Definição de Pix Saque ou Pix Troco.***
        /// <remarks>
        /// <para></para>
        /// Apenas um agrupamento por vez é permitido, quando há saque não há troco e vice-versa.
        /// <para></para>
        /// Quando uma cobrança imediata tem uma estrutura de retirada ela deixa de ser considerada Pix comum e passa à categoria de Pix Saque ou Pix Troco.
        /// <para></para>
        /// Para que o preenchimento do objeto retirada seja considerado válido as seguintes regras se aplicam:
        /// <para>1. Os campos modalidadeAgente e prestadorDoServicoDeSaque são de preenchimento obrigatório;</para>
        /// <para>2. Quando o saque estiver presente a cobrança deve respeitar as seguintes condições:
        /// <para></para>- O campo ValorOriginal deve ser preenchido com valor igual a 0.00 (zero);
        /// <para></para>- O campo ModalidadeAlteracao deve possuir o valor 0 (zero) explicitamente, ou implicitamente(pelo não preenchimento).</para>
        /// <para>3. Quando o troco estiver presente a cobrança deve respeitar as seguintes condições:</para>
        /// <para>- O campo ValorOriginal deve ser preenchido com valor maior que 0.00 (zero);</para>
        /// <para>- O campo ModalidadeAlteracao deve possuir o valor 0 (zero) explicitamente, ou implicitamente(pelo não preenchimento).</para>
        /// <para>4. IMPORTANTE: Quando usados o saque ou troco não será permitida a alteração do ValorOriginal recebido.
        /// Na presença de saque ou troco o recebimento do campo ModalidadeAlteracao com valor 1 (um) é considerado erro.</para>
        /// </remarks>
        /// </summary>
        [JsonProperty(Order = 4)]
        public PaySDKPixRetiradaVM Retirada { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes() { }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixRetiradaVM
    {
        /// <summary>
        /// Informações relacionadas ao saque.
        /// </summary>
        [JsonProperty(Order = 1)]
        public PaySDKPixSaqueVM Saque { get; set; }

        /// <summary>
        /// Informações relacionadas ao troco.
        /// </summary>
        [JsonProperty(Order = 2)]
        public PaySDKPixTrocoVM Troco { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixSaqueVM
    {
        /// <summary>
        /// Valor do saque efetuado. (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Valor { get; set; }

        /// <summary>
        /// Modalidade de alteração de valor do saque. Quando não preenchido o valor assumido é o 0 (zero).
        /// <para></para>
        /// Valores:
        /// <para></para>
        /// 0 - Pagador não pode alterar o valor. (Padrão)
        /// <para></para>
        /// 1 - Pagador pode alterar o valor.
        /// </summary>
        [JsonProperty(Order = 2)]
        public int ModalidadeAlteracao { get; set; }

        /// <summary>
        /// AGTEC: Agente Estabelecimento Comercial 
        /// <para></para>
        /// AGTOT:Agente Outra Espécie de Pessoa Jurídica ou Correspondente no País 
        /// <para></para>
        /// AGPSS: Agente Facilitador de Serviço de Saque 
        /// <para></para>
        /// (ATENÇÃO: no mapeamento para o campo 'modalidadeAgente', da pacs.008, esse valor deve ser substituído por AGFSS)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string ModalidadeAgente { get; set; }

        /// <summary>
        /// ISPB do Facilitador de Serviço de Saque
        /// </summary>
        [JsonProperty(Order = 4)]
        public string PrestadorDoServicoDeSaque { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixTrocoVM
    {
        /// <summary>
        /// Valor do troco efetuado. (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Valor { get; set; }

        /// <summary>
        /// Modalidade de alteração de valor do troco. Quando não preenchido o valor assumido é o 0 (zero).
        /// <para></para>
        /// Valores:
        /// <para></para>
        /// 0 - Pagador não pode alterar o valor. (Padrão)
        /// <para></para>
        /// 1 - Pagador pode alterar o valor.
        /// </summary>
        [JsonProperty(Order = 2)]
        public int ModalidadeAlteracao { get; set; }

        /// <summary>
        /// Valores:
        /// <para>- AGTEC: Agente Estabelecimento Comercial
        /// <para>- AGTOT: Agente Outra Espécie de Pessoa Jurídica ou Correspondente no País</para></para>
        /// </summary>
        [JsonProperty(Order = 3)]
        public string ModalidadeAgente { get; set; }

        /// <summary>
        /// ISPB do Facilitador de Serviço de Saque
        /// </summary>
        [JsonProperty(Order = 4)]
        public string PrestadorDoServicoDeSaque { get; set; }
    }
}