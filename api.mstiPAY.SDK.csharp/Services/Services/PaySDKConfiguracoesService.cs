using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Resources;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKConfiguracoesService : PaySDKHttpService, IPaySDKConfiguracoesService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;
        private const string URL_PATH = "/api/config";

        public PaySDKConfiguracoesService(PaySDKConfigAmbiente ambienteSDK):base(ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        /// <summary>
        /// Retorna o pagamento, através do id da fatura.
        /// </summary>
        /// <returns>ResultVM com os dados de configurações.</returns>
        public async Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(URL_PATH);
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(json);

                return new PaySDKResultVM<PaySDKConfiguracoesViewModel>()
                    .WithStatusCode(EPaySDKHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Atualiza as configurações do ambiente da empresa.
        /// </summary>
        /// <param name="data">Novos dados para atualizar dados de ambiente.</param>
        /// <returns>ResultVm com os dados atualizados.</returns>
        public async Task<EPaySDKHttpStatusCode> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(URL_PATH);
                var response = await PostAsync(data, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKConfiguracoesViewModel>>(json).HttpStatusCode;

                return EPaySDKHttpStatusCode.ServiceUnavailable;
            }   
            catch
            {
                throw;
            }
        }
    }
}