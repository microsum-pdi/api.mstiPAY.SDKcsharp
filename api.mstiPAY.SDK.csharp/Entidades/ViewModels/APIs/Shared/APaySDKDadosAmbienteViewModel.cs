namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.Shared
{
    public class APaySDKDadosAmbienteViewModel
    {
        public bool Ativo { get; set; }
        public bool ImplantacaoExecutada { get; set; }
        public PaySDKConfigBDViewModel? configBD { get; set; }
    }
}