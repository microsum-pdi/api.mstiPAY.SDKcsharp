using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    public class PaySDKConfigAPISicoobVM
    {
        public ConfigAPISicoobAmbienteVM Homologacao { get; set; }

        public ConfigAPISicoobAmbienteVM Producao { get; set; }

        public class ConfigAPISicoobAmbienteVM
        {
            /// <summary>
            /// Credencial obtida no portal: "https://developers.sicoob.com.br/"
            /// </summary>
            public string Client_id { get; set; }

            /// <summary>
            /// Número que identifica o contrato do beneficiário no Sisbr.
            /// </summary>
            public string NumeroCliente { get; set; }

            /// <summary>
            /// Número da Conta Corrente onde será realizado o crédito da liquidação do boleto.
            /// </summary>
            public string NumeroContaCorrente { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>Valor máximo: 2147483647</para>
            /// <para>Exemplo: 310000027</para> 
            /// </summary>
            public int NumeroProximaCobranca { get; set; }

            /// <summary>
            /// Configuração de WebHook habilitado
            /// <para>SIM/NÃO</para>
            /// </summary>
            public string WebHookHabilitado { get; set; }

            public bool IsValid()
            {
                return
                    !string.IsNullOrWhiteSpace(NumeroCliente) &&
                    !string.IsNullOrWhiteSpace(NumeroContaCorrente) &&
                    !string.IsNullOrWhiteSpace(Client_id) &&
                    !string.IsNullOrWhiteSpace(WebHookHabilitado);
            }
        }
    }
}
