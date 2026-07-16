using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoPagamento;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKBoletoPagamentoService : GenericServices, IPaySDKBoletoPagamentoService
    {
        private const string URL_ENDPOINT = "/pay/api/boleto-pagamento";

        public PaySDKBoletoPagamentoService(PaySDKConfigAmbiente ambiente): base(ambiente) { }

        /// <summary>
        /// Consulta boletos bancários de pagamento
        /// </summary>
        /// <param name="filtroBoletosPagamentos">Filtros para consulta dos Boletos Pagamentos.</param>
        /// <returns>ResultVM com os dados dos Boletos Pagamentos.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoPagamentoRespostaVM>> ObterPagamentos(PaySDKBoletoPagamentoFiltroVM filtroBoletosPagamentos)
        {
            var url = $"{configAmbienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}?Ambiente={filtroBoletosPagamentos.Ambiente}&Banco={filtroBoletosPagamentos.Banco}" + 
                      $"&DataVencimentoInicial={filtroBoletosPagamentos.DataVencimentoInicial}&DataVencimentoFinal={filtroBoletosPagamentos.DataVencimentoFinal}";

            try
            {
                var response = await ExecutaGet(url);
                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoPagamentoRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoPagamentoRespostaVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao Obter Boletos Pagamentos."
                     + "\nUrl: " + url 
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }
    }
}
