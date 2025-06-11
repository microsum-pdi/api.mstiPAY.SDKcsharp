using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoConciliacaoRespostaViewModel
    {
        public string IdTransacao { get; set; }
        public EPaySDKSituacaoBoletoCobranca Situacao { get; set; }
        public EPaySDKTipoAmbiente Ambiente { get; set; }
        public EPaySDKBancoIntegrador Banco { get; set; }
        public string Descricao { get; set; }
    }
}