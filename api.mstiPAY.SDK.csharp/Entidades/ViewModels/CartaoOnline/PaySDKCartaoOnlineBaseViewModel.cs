using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    public abstract class PaySDKCartaoOnlineBaseViewModel : PaySDKNotificavel
    {
        [JsonProperty(Order = 2)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Integradora que processará a transação
        /// </summary>
        [JsonProperty(Order = 3)]
        public EPaySDKCartaoOnlineIntegradora? Integradora { get; set; }

        /// <summary>
        /// Situação atual da transação
        /// </summary>
        [JsonProperty(Order = 4)]
        public EPaySDKSituacaoCartaoOnline? Situacao { get; set; }

        /// <summary>
        /// Numero de identificação do Pedido
        /// </summary>
        [JsonProperty(Order = 5)]
        public string NumeroPedidoVenda { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 6)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Informações do comprador
        /// </summary>
        [JsonProperty(Order = 7)]
        public PaySDKDadosClienteCartaoOnlineViewModel Cliente { get; set; }

        /// <summary>
        /// id único que identifica a requisição feita à integradora
        /// </summary>
        [JsonProperty(Order = 8)]
        public string idRequisicao { get; set; }

        [JsonProperty(Order = 9)]
        public PaySDKTransacaoCartaoOnlineCancelamentoViewModel Cancelamento { get; set; }
    }
}