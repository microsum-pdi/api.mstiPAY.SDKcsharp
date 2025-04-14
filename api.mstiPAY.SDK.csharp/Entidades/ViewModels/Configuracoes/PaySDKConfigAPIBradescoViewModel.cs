namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    public class PaySDKConfigAPIBradescoViewModel
    {
        public ConfigAPIBradescoAmbienteVM Homologacao { get; set; }
        
        public ConfigAPIBradescoAmbienteVM Producao { get; set; }

        public class ConfigAPIBradescoAmbienteVM
        {
            public string Client_key { get; set; }

            public string Client_secret { get; set; }

            public string Carteira { get; set; }

            /// <summary>
            /// Se houver Dígito verificador deve ser Preechido no formato (1111-1)
            /// </summary>
            public string Agencia { get; set; }

            /// <summary>
            /// Se houver DV (Dígito verificador) deve ser Preechido no formato (123456-1)
            /// </summary>
            public string Conta { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>Limite de 11 caracteres</para>
            /// <para>Exemplo: 3100000275</para> 
            /// </summary>
            public long NumeroProximaCobranca { get; set; }
        }
    }
}
