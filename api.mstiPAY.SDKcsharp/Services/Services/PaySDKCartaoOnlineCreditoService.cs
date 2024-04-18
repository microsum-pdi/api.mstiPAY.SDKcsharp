using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKCartaoOnlineCreditoService : PaySDKHttpService, IPaySDKCartaoOnlineCreditoService
    {
        public PaySDKCartaoOnlineCreditoService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasTransacoes(int limite = 100, int intervalo = 0)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito?limit={limite}&skip={intervalo}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroFatura(string idfatura)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/fatura/{idfatura}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/{id}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/integradora/{id}");
        }

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/cartao/online/credito/cancelar/{id}");
                var response = await PutAsync(new PaySDKCartaoCreditoViewModel(), URL);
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

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/cartao/online/credito/capturar/{id}");
                var response = await PutAsync(new PaySDKCartaoCreditoViewModel(), URL);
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

        public async Task<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/cartao/online/credito");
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

        public async Task<PaySDKResultVM<PaySDKCartaoCreditoViewModel>> TokenizarCartao(PaySDKTokenizarCartaoCreditoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/cartao/online/tokenizar");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKCartaoCreditoViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKCartaoCreditoViewModel>();
            }
            catch
            {
                throw;
            }
        }

        private async Task<PaySDKResultVM<T>> ExecutaGetAsync<T>(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<T>>(json);

                return GetResultVMFalhaConexaoAPI<T>();
            }
            catch
            {
                throw;
            }
        }
    }
}