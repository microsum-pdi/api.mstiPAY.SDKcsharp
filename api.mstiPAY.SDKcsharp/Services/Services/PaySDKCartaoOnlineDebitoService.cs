using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKCartaoOnlineDebitoService : PaySDKHttpService, IPaySDKCartaoOnlineDebitoService
    {
        public PaySDKCartaoOnlineDebitoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasAsTransacoes(int limite = 100, int intervalo = 0)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito?limit={limite}&skip={intervalo}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/integradora/{id}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/fatura/{idfatura}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/{id}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/cartao/online/debito");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }

        private async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ExecutaRequisicaoGetAsync(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(json); 
            
                return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }
    }
}