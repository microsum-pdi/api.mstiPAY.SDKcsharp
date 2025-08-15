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
        private const string URL_ENDPOINT = "/api/pay/ExtratoBancario";

        public PaySDKExtratoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<IPaySDKResultVM<PaySDKExtratoBancarioRespostaVM>> ObterExtratoBancario(PaySDKExtratoBancarioFiltroVM filtroExtratoBancario)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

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
                throw new Exception("Erro no serviço do SDK da api.Pay ao Obter Extrato Bancário." + " - "
                     + "\n" + "Url: " + url + "\n" + ex.PayGetAllInnerExceptionMessages());
            }
        }
    }
}
