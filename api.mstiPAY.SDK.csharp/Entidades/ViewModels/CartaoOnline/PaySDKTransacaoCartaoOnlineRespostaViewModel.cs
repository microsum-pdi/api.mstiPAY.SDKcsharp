using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKTransacaoCartaoOnlineRespostaViewModel : PaySDKCartaoOnlineBaseViewModel
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = 1)]
        [BsonIgnore]
        public string IdTransacao { get; set; }

        /// <summary>
        /// Informações do pagamento
        /// </summary>
        [JsonProperty(Order = 6)]
        public PaySDKPagamentoCartaoOnlineRespostaViewModel Pagamento { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            return;
        }
    }
}