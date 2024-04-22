namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoConciliacaoRespostaViewModel
    {
        public string IdTransacao { get; set; }
        public string Situacao { get; set; }
        public string Ambiente { get; set; }
        public string Banco { get; set; }
        public string Descricao { get; set; }
    }
}