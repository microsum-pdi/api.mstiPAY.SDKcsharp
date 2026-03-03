using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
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
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> SalvarTransacaoTEF(PaySDKTEFCriarTransacaoVM transacaoTEF)
        {
            string url = $"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoTEF, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTEFRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTEFRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao criar Transação TEF."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <inheritdoc/>
        public async Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> SalvarCancelamentoTEF(PaySDKTEFCancelarTransacaoVM transacaoCancelamentoTEF)
        {
            string url = $"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/cancelamento";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoCancelamentoTEF, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTEFRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTEFRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao enviar os dados de cancelamento da Transação TEF."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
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
                $"DataInicial={filtroTransacoes.DataInicial}&" +
                $"DataFinal={filtroTransacoes.DataFinal}&" +
                $"Limit={filtroTransacoes.Limit}&" +
                $"Skip={filtroTransacoes.Skip}");
        }
    }
}
