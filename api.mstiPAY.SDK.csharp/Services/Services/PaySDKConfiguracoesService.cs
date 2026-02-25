using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes;
using api.mstiPAY.SDKcsharp.Extensions;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKConfiguracoesService : PaySDKHttpService, IPaySDKConfiguracoesService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;
        private const string URL_ENDPOINT = "/pay/api/config";

        public PaySDKConfiguracoesService(PaySDKConfigAmbiente ambienteSDK):base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        /// <summary>
        /// Obtem as configurações do ambiente da empresa, configurado na API.Pay
        /// </summary>
        /// <returns>ResultVM com os dados de configurações.</returns>
        public async Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes()
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);
                var json     = await response.Content.ReadAsStringAsync();

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKConfiguracoesViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao obter as configurações do ambiente."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Atualiza as configurações do ambiente da empresa.
        /// </summary>
        /// <param name="data">Novos dados para atualizar dados de ambiente.</param>
        /// <returns>ResultVM com os dados atualizados.</returns>
        public async Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

            try
            {
                HttpResponseMessage response = await PostAsync(data, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKConfiguracoesViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao atualizar a configuração do ambiente."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }
    }
}