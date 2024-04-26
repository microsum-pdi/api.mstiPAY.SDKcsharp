using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Resources;
using Newtonsoft.Json;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [JsonSchemaExtensionData("exemple", 
    @"
        {
            ""Ambiente"": ""Homologação"",
            ""Integradora"": ""Cielo_API_eCommerce"",
            ""Cartao"": {
                ""Numero"": ""4485850725357440"",
                ""NomeTitular"": ""Teste Holder"",
                ""Validade"": ""10/2023"",
                ""CodigoSeguranca"": ""536"",
                ""SalvarCartao"": false,
                ""Bandeira"": ""Visa""
            }
        }
    ")]
    public class PaySDKTokenizarCartaoCreditoViewModel : PaySDKNotificavel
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
            
            //Adiciona o cartão na lista de itens validaveis
            if (Cartao != null)
            {
                AddNotifications(Cartao);
            }            

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (Ambiente == null)
            {
                AddNotification("Ambiente.", PaySDKDicionario.TransacaoCartaoTokenizacaoAmbienteInvalido);
            }

            if (Integradora == null)
            {
                AddNotification("Integradora.", PaySDKDicionario.TransacaoCartaoTokenizacaoIntegradoraInvalida);
            }

            if (Cartao == null)
            {
                AddNotification("Cartao.", PaySDKDicionario.TransacaoCartaoTokenizacaoCartaoInvalido);
            }
        }
    }
}