namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad
{
    public class PaySDKPagarCartaoSaidaUSBViewModel : PaySDKOperacaoCartaoUSBSaidaBaseViewModel
    {
       public string ComprovanteDoCliente { get; set; }

        public string ComprovanteDaLoja { get; set; }

        public string DADOS { get; set; }

        public PaySDKCancelamentoCartaoSaidaUSBViewModel Cancelamento { get; set; } 
    }
}