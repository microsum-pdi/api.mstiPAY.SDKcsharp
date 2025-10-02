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
    public class PaySDKCartaoOnlineDebitoService : PaySDKHttpService, IPaySDKCartaoOnlineDebitoService
    {
        private const string URL_ENDPOINT = "/api/pay/cartao/online/debito";

        public PaySDKCartaoOnlineDebitoService(PaySDKConfigAmbiente ambienteSDK): base(ambienteSDK)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Faz solicitação para criação de uma transação via cartão de débito online
        /// </summary>
        /// <param name="entidade"></param>
        /// <returns>ResultVm com os dados da transação criada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> CriarTransacaoDebito(PaySDKTransacaoCartaoOnlineRequisicaoViewModel entidade)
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
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação Cartão de Débito."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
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
            return await ExecutaRequisicaoGetAsync($"?limit={limite}&skip={intervalo}");
        }

        /// <summary>
        /// Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacao(string idTransacao)
        {
            return await ExecutaRequisicaoGetAsync($"/{idTransacao}");
        }

        /// <summary>
        /// Pesquisa uma transação através no número da fatura
        /// </summary>
        /// <param name="idFatura">Número da fatura.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecutaRequisicaoGetAsync($"/fatura/{idFatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações vinculada à integradora informada.</returns>
        public async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> PesquisaTransacaoAmbienteProcessamento(string idTransacao)
        {
            return await ExecutaRequisicaoGetAsync($"/integradora/{idTransacao}");
        }

        #endregion

        #region FUNÇÕES AUXILIARES

        private async Task<IPaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>> ExecutaRequisicaoGetAsync(string path)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + path;

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKTransacaoCartaoOnlineRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKTransacaoCartaoOnlineRespostaViewModel>();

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