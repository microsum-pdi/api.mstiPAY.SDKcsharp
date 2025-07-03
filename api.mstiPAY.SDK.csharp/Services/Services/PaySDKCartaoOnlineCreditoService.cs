using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKCartaoOnlineCreditoService : PaySDKHttpService, IPaySDKCartaoOnlineCreditoService
    {
        public PaySDKCartaoOnlineCreditoService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de crédito online
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar transação.</param>
        /// <returns>ResultVM com os dados da transação gerada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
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
        
        /// <summary>
        /// Obtem todas as transações efetuadas
        /// </summary>
        /// <param name="limite">Define limite de quantos registro retornar por requisição.</param>
        /// <param name="intervalo">Define quantos registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> GetAll(int limite = 100, int intervalo = 0)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Executa a captura do valor da uma transação
        /// </summary>
        /// <remarks>
        /// Deve ser utilizado quando a captura não é automatica
        /// </remarks>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string id)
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

        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/{id}");
        }

        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="id">ID da fatura.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/fatura/{idfatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="id">Identificação da integradora.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/integradora/{id}");
        }

        /// <summary>
        /// Executa o cancelamento de uma transação
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o resultado da operação de cancelamento.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string id)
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

        /// <summary>
        /// Tokenizar cartão
        /// </summary>
        /// <remarks>
        /// É uma plataforma que permite o armazenamento seguro de dados sensíveis de cartão de crédito. Estes dados são transformados em um código criptografrado chamado de “token”, que poderá ser armazenado em banco de dados.
        /// Com a plataforma, a loja poderá oferecer recursos como “Compra com 1 clique” e “Retentativa de envio de transação”, sempre preservando a integridade e a confidencialidade das informações.
        /// </remarks>
        /// <param name="entidade">Dados necessários para realizar a operação de tokenização.</param>
        /// <returns>ResultVM com o dados gerados.</returns>
        public async Task<IPaySDKResultVM<PaySDKCartaoCreditoViewModel>> TokenizarCartao(PaySDKTokenizarCartaoCreditoViewModel entidade)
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

        private async Task<IPaySDKResultVM<T>> ExecutaGetAsync<T>(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await ExecutaGet(URL);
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