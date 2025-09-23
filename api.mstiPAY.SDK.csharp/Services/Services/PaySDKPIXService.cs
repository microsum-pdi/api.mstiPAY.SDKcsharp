using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.PIX;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKPIXService : PaySDKHttpService, IPaySDKPIXService
    {
        private const string URL_ENDPOINT = "/api/pay/pix";

        public PaySDKPIXService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Registra uma Transação PIX Imediata na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPIX">Dados necessários para gerar a Transação PIX.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> GerarCobrancaImediata(PaySDKPIXImediatoCriarTransacaoVM transacaoPIX)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/imediato";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoPIX, url);
                
                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPIXRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPIXRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação PIX imediato."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Registra uma Transação PIX com Vencimento na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPIX">Dados necessários para gerar a Transação PIX.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> GerarCobrancaComVencimento(PaySDKPIXVencimentoCriarTransacaoVM transacaoPIX)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/vencimento";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoPIX, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPIXRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPIXRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação PIX com Vencimento."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Executa a baixa/cancelamento de uma transação PIX no ambiente de processamento da cobrança
        /// </summary>
        /// <param name="idTransacao">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> BaixarCobranca(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/{idTransacao}";

            try
            {
                HttpResponseMessage response = await PutAsync(new PaySDKPIXRespostaTransacaoVM(), url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPIXRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPIXRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao cancelar Transação PIX."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Retorna o resultado do processamento de um registro de transação PIX imediata salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> ObterTransacao(string idTransacao)
        {
            return await ExecuteGetAsync<PaySDKPIXRespostaTransacaoVM>($"/{idTransacao}");
        }

        /// <summary>
        /// Pesquisa uma transação PIX através do número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecuteGetAsync<PaySDKPIXRespostaTransacaoVM>($"/fatura/{idFatura}");
        }

        /// <summary>
        /// Obtem todas as cobranças registradas
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações deseja listar.</param>
        /// <param name="tipoTransacao">Define o tipo das transações</param>
        /// <param name="limit">Define quando registro buscar por requisição.</param>
        /// <param name="skip">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> ObterTodasAsTransacoes(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKTipoTransacaoPIX? tipoTransacao, int limit = 100, int skip = 0)
        {
            return await ExecuteGetAsync<PaySDKPIXRespostaTransacaoVM>($"?ambiente={ambiente}&situacao={situacao}&tipoTransacao={tipoTransacao}&limit={limit}&skip={skip}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação PIX, no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da trasação.</param>
        /// <returns>ResultVM com os dados da transação efetuada com integradora selecionada.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaTransacaoVM>> ObterTransacaoAmbienteProcessamento(string idTransacao)
        {
            return await ExecuteGetAsync<PaySDKPIXRespostaTransacaoVM>($"/{idTransacao}/integradora");
        }

        /// <summary>
        /// Obtem todas as transações registradas no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="ambiente">Ambiente das transações a serem listadas</param>
        /// <param name="tipoTransacao">Define o tipo das transações (Imediata|ComVencimento)</param>
        /// <param name="situacao">Define a Situação das Transações</param>
        /// <param name="banco">Banco das transações efetuadas</param>
        /// <param name="dataInicio">Data inicial da pesquisa. Intervalo máximo: 5 dias. (Formato: yyyy-MM-dd)</param>
        /// <param name="dataFim">Data final da pesquisa. Intervalo máximo: 5 dias. (Formato: yyyy-MM-dd)</param>
        /// <returns>ResultVM com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKPIXRespostaConsultaTransacoesResumido>> ObterTodasAsTransacoesAmbienteProcessamento(EPaySDKTipoAmbiente ambiente, EPaySDKTipoTransacaoPIX tipoTransacao, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKBancoIntegrador banco, DateTime dataInicio, DateTime dataFim)
        {
            return await ExecuteGetAsync<PaySDKPIXRespostaConsultaTransacoesResumido>($"/integradora?ambiente={ambiente}&tipoTransacao={tipoTransacao}&situacao={situacao}&banco={banco}&dataInicio={dataInicio}&dataFim={dataFim}");
        }

        /// <summary>
        /// Retorna uma string Base64 que representa a imagem do QRCode da Transação PIX
        /// </summary>
        public async Task<IPaySDKResultVM<string>> ObterQRCodePIX(string idTransacao)
        {
            return await ExecuteGetAsync<string>($"/{idTransacao}/qrcode");
        }

        #endregion

        #region FUNÇÕES AUXILIARES

        private async Task<IPaySDKResultVM<T>> ExecuteGetAsync<T>(string path)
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
