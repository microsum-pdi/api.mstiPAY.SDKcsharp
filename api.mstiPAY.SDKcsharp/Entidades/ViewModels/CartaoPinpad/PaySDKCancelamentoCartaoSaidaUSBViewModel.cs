namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad
{
    public class PaySDKCancelamentoCartaoSaidaUSBViewModel : PaySDKOperacaoCartaoUSBSaidaBaseViewModel
    {
        public string ControleVenda { get; set; }

        public string ComprovanteDoCliente { get; set; }

        public string ComprovanteDaLoja { get; set; }

        public string DADOS { get; set; }
    }
}