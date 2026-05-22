using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public abstract class PaySDKPixBaseCriarTransacaoVM : PaySDKNotificavel
    {
        /// <summary>
        /// Ambiente da transação
        /// </summary>
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Banco no qual será realizada a transação
        /// </summary>
        [JsonProperty(Order = 2)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// O campo solicitacaoPagador, opcional, determina um texto a ser apresentado ao pagador para que ele possa digitar uma informação correlata, 
        /// em formato livre, a ser enviada ao recebedor. 
        /// <para></para>
        /// Esse texto será preenchido, na pacs.008, pelo PSP do pagador, no campo RemittanceInformation. 
        /// O tamanho do campo na pacs.008 está limitado a 140 caracteres.
        /// </summary>
        [JsonProperty(Order = 3)]
        public string SolicitacaoPagador { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 4)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Valores monetários referentes à cobrança. (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 5)]
        public string ValorOriginal { get; set; }

        /// <summary>
        /// Identificador da localização do payload.
        /// </summary>
        [JsonProperty(Order = 6)]
        public PaySDKPixLocVM Loc { get; set; }

        /// <summary>
        /// Os campos aninhados sob o objeto pagador são opcionais e identificam o devedor, 
        /// ou seja, a pessoa ou a instituição a quem a cobrança está endereçada. 
        /// <para></para>
        /// Em transações Pix imediatas, é utilizado somente os valores dos campos: 'TipoInscricao', 'NumeroInscricao' e 'Nome';
        /// </summary>
        [JsonProperty(Order = 7)]
        public PaySDKPagadorSharedVM Pagador { get; set; }

        /// <summary>
        /// Informações adicionais
        /// <para></para>
        /// Cada respectiva informação adicional contida na lista (nome e valor) deve ser apresentada ao pagador.
        /// </summary>
        [JsonProperty(Order = 8)]
        public PaySDKPixInfoAdicionaisVM[] InformacoesAdicionais { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixLocVM
    {
        /// <summary>
        /// Id da location
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Id { get; set; }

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

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPixInfoAdicionaisVM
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
