using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix;
using api.mstiPAY.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKPixsService : PaySDKHttpService, IPaySDKPixsService
    {
        private const string URL_ENDPOINT = "/pay/api/pix";

        public PaySDKPixsService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Registra uma Transação Pix Imediata na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPix">Dados necessários para gerar a Transação Pix.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> GerarCobrancaImediata(PaySDKPixsImediatoCriarTransacaoVM transacaoPix)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/imediato";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoPix, url);
                
                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPixsRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPixsRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação Pix imediato."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Registra uma Transação Pix com Vencimento na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPix">Dados necessários para gerar a Transação Pix.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> GerarCobrancaComVencimento(PaySDKPixsVencimentoCriarTransacaoVM transacaoPix)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/vencimento";

            try
            {
                HttpResponseMessage response = await PostAsync(transacaoPix, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPixsRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPixsRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar Transação Pix com Vencimento."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Executa a baixa/cancelamento de uma transação Pix no ambiente de processamento da cobrança
        /// </summary>
        /// <param name="idTransacao">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> BaixarCobranca(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/{idTransacao}";

            try
            {
                HttpResponseMessage response = await PutAsync(new PaySDKPixsRespostaTransacaoVM(), url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKPixsRespostaTransacaoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKPixsRespostaTransacaoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao cancelar Transação Pix."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Retorna o resultado do processamento de um registro de transação Pix imediata salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacao(string idTransacao)
        {
            return await ExecuteGetPadrao<PaySDKPixsRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/{idTransacao}");
        }

        /// <summary>
        /// Pesquisa uma transação Pix através do número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecuteGetPadrao<PaySDKPixsRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/fatura/{idFatura}");
        }

        /// <summary>
        /// Obtem todas as cobranças registradas
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações deseja listar.</param>
        /// <param name="tipoTransacao">Define o tipo das transações</param>
        /// <param name="limit">Define o limite de registros retornados por requisição. (default: 100)</param>
        /// <param name="skip">Define quantos registros ignorar para que então o limite seja aplicado. (default: 0)</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTodasAsTransacoes(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKTipoTransacaoPIX? tipoTransacao, int limit = 100, int skip = 0)
        {
            return await ExecuteGetPadrao<PaySDKPixsRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}?ambiente={ambiente}&situacao={situacao}&tipoTransacao={tipoTransacao}&limit={limit}&skip={skip}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação Pix, no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da trasação.</param>
        /// <returns>ResultVM com os dados da transação efetuada com integradora selecionada.</returns>
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacaoAmbienteProcessamento(string idTransacao)
        {
            return await ExecuteGetPadrao<PaySDKPixsRespostaTransacaoVM>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/{idTransacao}/integradora");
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
        public async Task<IPaySDKResultVM<PaySDKPixsRespostaConsultaTransacoesResumido>> ObterTodasAsTransacoesAmbienteProcessamento(EPaySDKTipoAmbiente ambiente, EPaySDKTipoTransacaoPIX tipoTransacao, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKBancoIntegrador banco, DateTime dataInicio, DateTime dataFim)
        {
            return await ExecuteGetPadrao<PaySDKPixsRespostaConsultaTransacoesResumido>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/integradora?ambiente={ambiente}&tipoTransacao={tipoTransacao}&situacao={situacao}&banco={banco}&dataInicio={dataInicio}&dataFim={dataFim}");
        }

        /// <summary>
        /// Retorna uma string Base64 que representa a imagem do QRCode da Transação Pix
        /// </summary>
        /// <param name="idTransacao">ID da Transação</param>
        /// <returns>ResultVM com uma string que representa a imagem do QRCode da Transação Pix</returns>
        public async Task<IPaySDKResultVM<string>> ObterQRCodePix(string idTransacao)
        {
            return await ExecuteGetPadrao<string>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/{idTransacao}/qrcode");
        }

        #endregion
    }
}
