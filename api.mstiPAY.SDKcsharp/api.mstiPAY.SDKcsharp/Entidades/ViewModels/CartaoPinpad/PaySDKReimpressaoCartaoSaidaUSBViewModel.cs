namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad
{
    public class PaySDKReimpressaoCartaoSaidaUSBViewModel : PaySDKOperacaoCartaoUSBSaidaBaseViewModel
    {
        public string? ComprovanteDoCliente { get; set; }

        public string? ComprovanteDaLoja { get; set; }

        public string? DADOS { get; set; }
    }
}