namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKConfiguracoesViewModel
    {
        public PaySDKConfiguracoesViewModel()
        {
            ConfigCartaoOnlineCielo_API_3_0 = new();
            ConfigAPIBancoDoBrasil          = new();
        }

        public string IdConfig { get; set; }

        /// <summary>
        /// Esta url será acionada pela amiPay, sempre que um pagamento for baixado
        /// A finalidade é fazer a conciliação automática, em tempo real das quitações
        /// </summary>
        public string UrlNotificacaoQuitacao { get; set; }

        public PaySDKConfigCartaoOnlineCielo_API_3_0_VM ConfigCartaoOnlineCielo_API_3_0 { get; set; }

        public PaySDKConfigAPIBancoDoBrasilVM ConfigAPIBancoDoBrasil { get; set; }
    }
}