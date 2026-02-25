using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Extensions;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKCartaoOnlineCreditoService : PaySDKHttpService, IPaySDKCartaoOnlineCreditoService
    {
        private const string URL_ENDPOINT = "/pay/api/cartao/online/credito";

        public PaySDKCartaoOnlineCreditoService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de crédito online
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar transação.</param>
        /// <returns>ResultVM com os dados da transação gerada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoCredito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

            try
            {
                HttpResponseMessage response = await PostAsync(entidade, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação Cartão de Crédito."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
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
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Executa a captura do valor da uma transação
        /// </summary>
        /// <remarks>
        /// Deve ser utilizado quando a captura não é automatica
        /// </remarks>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CapturarTransacao(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/capturar/{idTransacao}";

            try
            {
                HttpResponseMessage response = await PutAsync(new PaySDKCartaoCreditoViewModel(), url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao capturar Transação Cartão de Crédito."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string idTransacao)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/{idTransacao}");
        }

        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura.</param>
        /// <returns>ResultVm com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/fatura/{idFatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificação da integradora.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string idTransacao)
        {
            return await ExecutaGetAsync<PaySDKTransacaoCartaoOnlineRespostaViewModel>($"/integradora/{idTransacao}");
        }

        /// <summary>
        /// Executa o cancelamento de uma transação
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o resultado da operação de cancelamento.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CancelarTransacao(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/cancelar/{idTransacao}";

            try
            {
                HttpResponseMessage response = await PutAsync(new PaySDKCartaoCreditoViewModel(), url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao cancelar Transação Cartão de Crédito."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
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
            string url = ambienteSDK.URL.TrimEnd('/') + "/pay/api/cartao/online/tokenizar";
            try
            {
                HttpResponseMessage response = await PostAsync(entidade, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKCartaoCreditoViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKCartaoCreditoViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao Tokenizar Transação Cartão de Crédito."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        #endregion

        #region FUNÇÕES AUXILIARES

        private async Task<IPaySDKResultVM<T>> ExecutaGetAsync<T>(string path)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + path;

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);
                
                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<T>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<T>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao realizar requisição GET."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        #endregion
    }
}