using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public abstract class PaySDKCartaoOnlineBaseViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Ambiente da transação
        /// </summary>
        [JsonProperty(Order = 2)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Integradora que processará a transação
        /// </summary>
        [JsonProperty(Order = 3)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKCartaoOnlineIntegradora Integradora { get; set; }

        /// <summary>
        /// Situação atual da transação
        /// </summary>
        [JsonProperty(Order = 4)]
        [BsonRepresentation(BsonType.String)]
        public EPaySDKSituacaoTransacaoCartao Situacao { get; set; }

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

        /// <summary>
        /// Dados de cancelamento
        /// </summary>
        [JsonProperty(Order = 9)]
        public PaySDKTransacaoCartaoOnlineCancelamentoViewModel Cancelamento { get; set; }
    }
}