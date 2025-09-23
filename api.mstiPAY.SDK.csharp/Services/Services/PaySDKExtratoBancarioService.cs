using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKExtratoBancarioService : PaySDKHttpService, IPaySDKExtratoBancarioService
    {
        private const string URL_ENDPOINT = "/api/pay/extrato-bancario";

        public PaySDKExtratoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        /// <summary>
        /// Retorna o extrato de movimentações bancárias.
        /// </summary>
        /// <param name="filtroExtratoBancario">Filtros para consulta do Extrato.</param>
        /// <returns>ResultVM com o dados do Extrato Bancário.</returns>
        public async Task<IPaySDKResultVM<PaySDKExtratoBancarioRespostaVM>> ObterExtratoBancario(PaySDKExtratoBancarioFiltroVM filtroExtratoBancario)
        {
            string url = $"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}?Ambiente={filtroExtratoBancario.Ambiente}&Banco={filtroExtratoBancario.Banco}" 
                        + $"&DataInicial={filtroExtratoBancario.DataInicial}&DataFinal={filtroExtratoBancario.DataFinal}";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKExtratoBancarioRespostaVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKExtratoBancarioRespostaVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao Obter Extrato Bancário."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }
    }
}
