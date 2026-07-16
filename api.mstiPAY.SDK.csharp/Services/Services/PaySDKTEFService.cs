using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKTEFService : GenericServices, IPaySDKTEFService
    {
        private const string URL_ENDPOINT = "/pay/api/tef";

        public PaySDKTEFService(PaySDKConfigAmbiente ambiente) : base(ambiente) { }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacao(string id)
        {
            return await ExecuteGet<PaySDKTEFRespostaTransacaoVM>($"{configAmbienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/{id}");
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecuteGet<PaySDKTEFRespostaTransacaoVM>($"{configAmbienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/fatura/{idFatura}");
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTodasAsTransacoes(PaySDKFiltroTEFVM filtroTransacoes)
        {
            return await ExecuteGet<PaySDKTEFRespostaTransacaoVM>($"{configAmbienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}?" +
                $"Ambiente={filtroTransacoes.Ambiente}&" +
                $"TipoOperacao={filtroTransacoes.TipoOperacao}&" +
                $"Situacao={filtroTransacoes.Situacao}&" +
                $"Limit={filtroTransacoes.Limit}&" +
                $"Skip={filtroTransacoes.Skip}");
        }
    }
}
