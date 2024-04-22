namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKClienteTokenViewModel
    {
        public string Token { get; set; }
        public string HashToken { get; set; }
        public string AesToken { get; set; }
        public DateTime Geracao { get; set; }
        public DateTime Revogacao { get; set; }
    }
}