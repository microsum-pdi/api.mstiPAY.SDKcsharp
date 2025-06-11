using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using Newtonsoft.Json;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.PIX
{
    [JsonSchemaExtensionData("example",
    @"
    {
        ""Ambiente"": ""Homologação"",
        ""Banco"": ""BancoBrasil"",
        ""Expiracao"": 3600,
        ""SolicitacaoPagador"": ""Transação PIX Teste"",
        ""IdFatura"": ""ABCDEF12345"",
        ""Valor"": {
            ""Original"": ""12345""
        },
        ""Pagador"": {
            ""TipoInscricao"": 2,
            ""NumeroInscricao"": ""05462662000105"",
            ""Nome"": ""Microsum Tecnologia LTDA""
        },
        ""InfoAdicionais"": [
            {
                ""nome"": ""Teste"",
                ""valor"": ""Informação Adicional a ser apresentada ao pagador""
            }
        ]
    }
    ")]
    public class PaySDKPIXImediatoCriarTransacaoVM
    {
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        [JsonProperty(Order = 2)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Tempo de vida da cobrança, especificado em segundos a partir da data de criação
        /// </summary>
        [JsonProperty(Order = 3)]
        public int Expiracao { get; set; }

        /// <summary>
        /// O campo solicitacaoPagador, opcional, determina um texto a ser apresentado ao pagador para que ele possa digitar uma informação correlata, 
        /// em formato livre, a ser enviada ao recebedor. 
        /// <para></para>
        /// Esse texto será preenchido, na pacs.008, pelo PSP do pagador, no campo RemittanceInformation. 
        /// O tamanho do campo na pacs.008 está limitado a 140 caracteres.
        /// </summary>
        [JsonProperty(Order = 4)]
        public string SolicitacaoPagador { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 5)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Valores monetários referentes à cobrança.
        /// </summary>
        [JsonProperty(Order = 6)]
        public Valor Valor { get; set; }

        /// <summary>
        /// Identificador da localização do payload.
        /// </summary>
        [JsonProperty(Order = 7)]
        public Loc Loc { get; set; }

        /// <summary>
        /// Os campos aninhados sob o objeto pagador são opcionais e identificam o devedor, 
        /// ou seja, a pessoa ou a instituição a quem a cobrança está endereçada. 
        /// <para></para>
        /// Em transações PIX imediatas, é utilizado somente os valores dos campos: 'TipoInscricao', 'NumeroInscricao' e 'Nome';
        /// </summary>
        [JsonProperty(Order = 8)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        /// <summary>
        /// Informações adicionais
        /// <para></para>
        /// Cada respectiva informação adicional contida na lista (nome e valor) deve ser apresentada ao pagador.
        /// </summary>
        [JsonProperty(Order = 9)]
        public InfoAdicionais[] InfoAdicionais { get; set; }
    }

    public class Loc
    {
        /// <summary>
        /// Id da location
        /// </summary>
        [JsonProperty(Order = 1)]
        public int Id { get; set; }

        /// <summary>
        /// Localização do Payload a ser informada na criação da cobrança.
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Location { get; set; }

        /// <summary>
        /// Tipo da cobrança
        /// </summary>
        [JsonProperty(Order = 3)]
        public string TipoCob { get; set; }

        /// <summary>
        /// Data em que a location foi criada. (Formato: yyyy-MM-dd)
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Criacao { get; set; }
    }

    public class Valor
    {
        /// <summary>
        /// Valor original da cobrança. 
        /// (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Original { get; set; }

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
        [JsonProperty(Order = 2)]
        public int ModalidadeAlteracao { get; set; }

        /// <summary>
        /// É uma estrutura opcional relacionada ao conceito de recebimento de numerário. 
        /// <para></para>
        /// Apenas um agrupamento por vez é permitido, quando há saque não há troco e vice-versa.
        /// <para></para>
        /// Quando uma cobrança imediata tem uma estrutura de retirada ela deixa de ser considerada Pix comum e passa à categoria de Pix Saque ou Pix Troco.
        /// <para></para>
        /// Para que o preenchimento do objeto retirada seja considerado válido as seguintes regras se aplicam:
        /// <para>1. Os campos modalidadeAgente e prestadorDoServicoDeSaque são de preenchimento obrigatório;</para>
        /// <para>2. Quando o saque estiver presente a cobrança deve respeitar as seguintes condições:
        /// - O campo valor.original deve ser preenchido com valor igual a 0.00 (zero);
        /// - O campo valor.modalidadeAlteracao deve possuir o valor 0 (zero) explicitamente, ou implicitamente(pelo não preenchimento).</para>
        /// <para>3. Quando o troco estiver presente a cobrança deve respeitar as seguintes condições:</para>
        /// <para>- O campo valor.original deve ser preenchido com valor maior que 0.00 (zero);</para>
        /// <para>- O campo valor.modalidadeAlteracao deve possuir o valor 0 (zero) explicitamente, ou implicitamente(pelo não preenchimento).</para>
        /// <para>4. IMPORTANTE: Quando usados o saque ou troco não será permitida a alteração do valor.original recebido.
        /// Na presença de saque ou troco o recebimento do campo valor.modalidadeAlteracao com valor 1 (um) é considerado erro.</para>
        /// </summary>
        [JsonProperty(Order = 3)]
        public Retirada Retirada { get; set; }
    }

    public class Retirada
    {
        /// <summary>
        /// Informações relacionadas ao saque.
        /// </summary>
        [JsonProperty(Order = 1)]
        public Saque Saque { get; set; }

        /// <summary>
        /// Informações relacionadas ao troco.
        /// </summary>
        [JsonProperty(Order = 2)]
        public Troco Troco { get; set; }
    }

    public class Saque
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

    public class Troco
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

    public class InfoAdicionais
    {
        /// <summary>
        /// Nome do campo.
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Nome { get; set; }

        /// <summary>
        /// Dados do campo.
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Valor { get; set; }
    }
}