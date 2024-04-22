using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    public class PaySDKTokenizarCartaoCreditoViewModel
    {
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente? Ambiente { get; set; }

        /// <summary>
        /// Integradora que processará a tokenização
        /// </summary>
        [JsonProperty(Order = 2)]
        public EPaySDKCartaoOnlineIntegradora? Integradora { get; set; }

        [JsonProperty(Order = 3)]
        public PaySDKCartaoCreditoViewModel? Cartao { get; set; }

        public PaySDKTokenizarCartaoCreditoViewModel() { }
        
        public PaySDKTokenizarCartaoCreditoViewModel(EPaySDKTipoAmbiente? ambiente, 
                                                      EPaySDKCartaoOnlineIntegradora? integradora, 
                                                      PaySDKCartaoCreditoViewModel? cartao)
        {
            Ambiente    = ambiente;
            Integradora = integradora;
            Cartao      = cartao;
        }
    }
}