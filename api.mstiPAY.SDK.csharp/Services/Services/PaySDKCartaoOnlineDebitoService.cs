using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKCartaoOnlineDebitoService : PaySDKHttpService, IPaySDKCartaoOnlineDebitoService
    {
        public PaySDKCartaoOnlineDebitoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
        }

        /// <summary>
        /// Lista todas as transações efetuadas (paginada).
        /// </summary>
        /// <returns></returns>
        /// <param name="limite">Define o máximo de registros que pode ser retornado por requisição.</param>
        /// <param name="intervalo">Define quantos registros deve ser ignorado para que então selecione o limite definido.</param>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasAsTransacoes(int limite = 100, int intervalo = 0)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Lista todas as transações vinculadas ao integrador.
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações vinculada à integradora informada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/integradora/{id}");
        }

        /// <summary>
        /// Busca uma transação pelo número da fatura.
        /// </summary>
        /// <param name="idfatura">Número da fatura.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/fatura/{idfatura}");
        }

        /// <summary>
        /// Busca uma transação pelo ID da ta transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/{id}");
        }

        /// <summary>
        /// Gera transação via cartão de débito.
        /// </summary>
        /// <param name="model"></param>
        /// <returns>ResultVm com os dados da transação criada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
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

        private async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ExecutaRequisicaoGetAsync(string path)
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