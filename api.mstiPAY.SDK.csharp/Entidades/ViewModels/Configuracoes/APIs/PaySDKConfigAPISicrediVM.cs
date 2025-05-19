namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// 
    /// </summary>
    public class PaySDKConfigAPISicrediVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPISicrediAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPISicrediAmbienteVM Producao { get; set; }

        public class ConfigAPISicrediAmbienteVM
        {
            /// <summary>
            /// Código de convênio - Código gerado no momento da contratação do produto Cobrança na sua agência.
            /// </summary>
            public string CodigoBeneficiario { get; set; }

            /// <summary>
            /// Código de Acesso gerado no Internet Banking - Utilizado para autenticação
            /// </summary>
            public string Password { get; set; }

            /// <summary>
            /// Access token gerado no portal do desenvolvedor - Utilizado para autenticação e para requisições
            /// </summary>
            public string ApiKey { get; set; }

            /// <summary>
            /// Código da cooperativa do beneficiário
            /// </summary>
            public string Cooperativa { get; set; }

            /// <summary>
            /// Código da agência do beneficiário
            /// </summary>
            public string Posto { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>(livre escolha, de 00000 a 99999)</para>
            /// </summary>
            public int NumeroProximaCobranca { get; set; }
        }
    }
}
