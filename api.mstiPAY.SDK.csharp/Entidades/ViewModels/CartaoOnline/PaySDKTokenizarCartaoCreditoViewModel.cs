using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [JsonSchemaExtensionData("example", 
    @"
        {
            ""Ambiente"": ""Homologação"",
            ""Integradora"": ""Cielo_API_eCommerce"",
            ""Cartao"": {
                ""Numero"": ""4485850725357440"",
                ""NomeTitular"": ""Teste Holder"",
                ""Validade"": ""10/2030"",
                ""CodigoSeguranca"": ""536"",
                ""SalvarCartao"": ""false"",
                ""Bandeira"": ""Visa""
            }
        }
    ")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKTokenizarCartaoCreditoViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Ambiente da transação
        /// </summary>
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Integradora que processará a tokenização
        /// </summary>
        [JsonProperty(Order = 2)]
        public EPaySDKCartaoOnlineIntegradora Integradora { get; set; }

        /// <summary>
        /// Dados do cartão
        /// </summary>
        [JsonProperty(Order = 3)]
        public PaySDKCartaoCreditoViewModel Cartao { get; set; }

        public PaySDKTokenizarCartaoCreditoViewModel() { }
        
        public PaySDKTokenizarCartaoCreditoViewModel(EPaySDKTipoAmbiente ambiente, 
                                                      EPaySDKCartaoOnlineIntegradora integradora, 
                                                      PaySDKCartaoCreditoViewModel cartao)
        {
            Ambiente    = ambiente;
            Integradora = integradora;
            Cartao      = cartao;

            //Adiciona o cartão na lista de itens validaveis
            Cartao?.ExecutaValidacoes();

            ExecutaValidacoes();
        }

        public override void ExecutaValidacoes()
        {
            if (Ambiente == null)
            {
                AddNotification("Ambiente: " + PaySDKDicionario.TransacaoCartaoTokenizacaoAmbienteInvalido);
            }

            if (Integradora == 0)
            {
                AddNotification("Integradora: " + PaySDKDicionario.TransacaoCartaoTokenizacaoIntegradoraInvalida);
            }

            if (Cartao == null)
            {
                AddNotification("Cartao: " + PaySDKDicionario.TransacaoCartaoTokenizacaoCartaoInvalido);
            }
        }
    }
}