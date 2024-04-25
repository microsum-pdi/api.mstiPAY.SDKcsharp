using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKCartaoOnlineCreditoService : PaySDKHttpService, IPaySDKCartaoOnlineCreditoService
    {
        public PaySDKCartaoOnlineCreditoService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        /// <summary>
        /// Lista todas as transações (paginada).
        /// </summary>
        /// <param name="limite">Define limite de quantos registro retornar por requisição.</param>
        /// <param name="intervalo">Define quantos registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTodasTransacoes(int limite = 100, int intervalo = 0)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Busca transação gerada previamente pelo ID da fatura.
        /// </summary>
        /// <param name="id">ID da fatura.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPeloNumeroFatura(string idfatura)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/fatura/{idfatura}");
        }

        /// <summary>
        /// Busca transação gerada previamente pelo ID da transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacaoPorID(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/{id}");
        }

        /// <summary>
        /// Busca um transação vinculada uma integradora.
        /// </summary>
        /// <param name="id">Identificação da integradora.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> BuscaTransacoesPeloIntegrador(string id)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/api/cartao/online/credito/integradora/{id}");
        }

        /// <summary>
        /// Executa o cancelamento de uma transação.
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
        /// Gera uma transação via cartão de crédito.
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
        /// É uma plataforma que permite o armazenamento seguro de dados sensíveis de cartão de crédito. Estes dados são transformados em um código criptografrado chamado de “token”, que poderá ser armazenado em banco de dados. Com a plataforma, a loja poderá oferecer recursos como “Compra com 1 clique” e “Retentativa de envio de transação”, sempre preservando a integridade e a confidencialidade das informações.
        /// </summary>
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

        /// <summary>
        /// Faz a captura do valor de uma transação.
        /// </summary>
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

        private async Task<IPaySDKResultVM<T>> ExecutaGetAsync<T>(string path)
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