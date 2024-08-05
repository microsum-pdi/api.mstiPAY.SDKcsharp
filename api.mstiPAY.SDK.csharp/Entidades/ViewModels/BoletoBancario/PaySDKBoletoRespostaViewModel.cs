using System.Runtime.Serialization;
using NetBarcode;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoRespostaViewModel : PaySDKBoletoBancoBrasilRespostaViewModel
    {
        /// <summary>
        /// Número unico da transação gerado pela API, 
        /// é por meio deste id que o cliente da API consultará o status da solicitação
        /// </summary>
        [JsonProperty(Order = -1)]
        public string IdTransacao { get; set; }

        [JsonProperty(Order = 0)]
        public string NumeroTituloBeneficiario { get; set; }

        [IgnoreDataMember]
        public string CodigoBarrasB64
        {
            get
            {
                var barcode = new Barcode(CodigoBarraNumerico, false, 600, 70);
                return barcode.GetBase64Image();
            }
        }        
    }
}