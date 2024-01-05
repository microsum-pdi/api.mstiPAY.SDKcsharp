using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad
{
    public class PaySDKFiltroOperacoesCartaoViewModel
    {
        public EPaySDKCartaoTipoOperacao TipoDeOperacao { get; set; } = EPaySDKCartaoTipoOperacao.Todas;

        public string ResultadoOperacao { get; set; }

        public string CodigoDeControle { get; set; } = "";

      //  [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        public DateTime DataInicial { get; set; }

       // [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        public DateTime DataFinal { get; set; } = DateTime.Now;

        public decimal ValorDaOperacao { get; set; }

        public PaySDKFiltroOperacoesCartaoViewModel()
        {
            DataInicial = GetDataHoje();
        }

        private DateTime GetDataHoje()
        {
            DateTime hoje = DateTime.Now;

            hoje = new DateTime(hoje.Year, hoje.Month, hoje.Day, 0, 0, 0);

            return hoje;
        }
    }
}