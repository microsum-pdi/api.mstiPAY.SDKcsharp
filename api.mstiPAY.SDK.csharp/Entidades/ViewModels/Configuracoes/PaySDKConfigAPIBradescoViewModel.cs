namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    public class PaySDKConfigAPIBradescoViewModel
    {
        public ConfigAPIBradescoAmbienteVM Homologacao { get; set; }
        
        public ConfigAPIBradescoAmbienteVM Producao { get; set; }

        public class ConfigAPIBradescoAmbienteVM
        {
            public string Id_organizacao { get; set; }

            public string Client_key { get; set; }

            public string Client_secret { get; set; }

            public string Carteira { get; set; }

            public string Agencia { get; set; }

            public string Conta { get; set; }

            public string NuNegociacao { get; set; }
        }
    }
}
