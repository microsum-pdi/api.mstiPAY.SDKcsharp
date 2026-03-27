using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKTEFService : PaySDKHttpService, IPaySDKTEFService
    {
        private const string URL_ENDPOINT = "/pay/api/tef";

        public PaySDKTEFService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacao(string id)
        {
            return await ExecuteGetPadrao<PaySDKTEFRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/{id}");
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecuteGetPadrao<PaySDKTEFRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/fatura/{idFatura}");
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTodasAsTransacoes(PaySDKFiltroTEFVM filtroTransacoes)
        {
            return await ExecuteGetPadrao<PaySDKTEFRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}?" +
                $"Ambiente={filtroTransacoes.Ambiente}&" +
                $"TipoOperacao={filtroTransacoes.TipoOperacao}&" +
                $"Situacao={filtroTransacoes.Situacao}&" +
                $"Limit={filtroTransacoes.Limit}&" +
                $"Skip={filtroTransacoes.Skip}");
        }
    }
}
