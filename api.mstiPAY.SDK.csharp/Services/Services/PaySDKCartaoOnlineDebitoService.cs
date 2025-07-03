using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKCartaoOnlineDebitoService : PaySDKHttpService, IPaySDKCartaoOnlineDebitoService
    {
        public PaySDKCartaoOnlineDebitoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
        }

        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de débito online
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

        /// <summary>
        /// Obtem todas as transações efetuadas
        /// </summary>
        /// <returns></returns>
        /// <param name="limite">Define o máximo de registros que pode ser retornado por requisição.</param>
        /// <param name="intervalo">Define quantos registros deve ser ignorado para que então selecione o limite definido.</param>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> GetAll(int limite = 100, int intervalo = 0)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/{id}");
        }

        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="idfatura">Número da fatura.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/fatura/{idfatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações vinculada à integradora informada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string id)
        {
            return await ExecutaRequisicaoGetAsync($"/api/cartao/online/debito/integradora/{id}");
        }

        private async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ExecutaRequisicaoGetAsync(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await ExecutaGet(URL);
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