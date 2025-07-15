using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDKcsharp.Extensions;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKBoletoBancarioService : PaySDKHttpService, IPaySDKBoletoBancarioService
    {
        private const string URL_ENDPOINT = "/api/pay/boleto";

        public PaySDKBoletoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Registra um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="boleto">Dados necessários para gerar o boleto de cobrança.</param>
        /// <returns>ResultVM com o dados gerado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoCriacaoRequisicaoViewModel boleto)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

            try
            {
                HttpResponseMessage response = await PostAsync(boleto, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar boleto." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Atualiza um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="entidade">Novos dados para atualizar o boleto de cobrança.</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT;

            try
            {
                HttpResponseMessage response = await PutAsync(entidade, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao atualizar boleto." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Obtem todas as cobranças registradas
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define um quais tipo de transações deseja listar.</param>
        /// <param name="limite">Define quando registro buscar por requisição.</param>
        /// <param name="intervalo">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0)
        {
            string url = $"?ambiente={ambiente}&situacao={situacao}&limit={limite}&skip={intervalo}";

            return await ExecuteGetAsync(url);
        }

        /// <summary>
        /// Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto
        /// </summary>
        /// <param name="idTransacao">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/{idTransacao}";

            try
            {
                HttpResponseMessage response = await PutAsync(new PaySDKBoletoRespostaViewModel(), url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao baixar/cancelar boleto." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Retorna o resultado do processamento de um registro de cobrança salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobranca(string idTransacao)
        {
            return await ExecuteGetAsync($"/{idTransacao}");
        }
        
        /// /// <summary>
        /// Pesquisa um boleto de cobrança através no número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idFatura)
        {
            return await ExecuteGetAsync($"/fatura/{idFatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de um registro de cobrança, no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações efetuadas com integradora selecionada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobrancaAmbienteProcessamento(string idTransacao)
        {
            return await ExecuteGetAsync($"/{idTransacao}/integradora");
        }

        /// <summary>
        /// Obtem todas as cobranças registradas no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="ambiente">Ambiente que seja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações que deseja listar.</param>
        /// <param name="banco">Define qual banco deseja pesquisar.</param>
        /// <returns>ResultVm com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>> ObterTodasAsCobrancasAmbienteProcessamento(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoIntegrador banco)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/integradora?ambiente={ambiente}&situacao={situacao}&banco={banco}";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao obter cobranças." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Executa o processo de conciliação de boletos pendentes, de forma síncrona
        /// </summary>
        /// <remarks>
        /// 
        ///  # As ações esperadas são:
        ///  
        /// * Pesquisa os boletos pendentes no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Verifica seus estados na API em que foram registrados;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, atualiza seus estados no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, aciona o webhook de notificação de quitação;
        /// <para></para> 
        /// * Gera e retorna o relatório completo com as possíveis alterações de situação de cada título cobrança.
        /// </remarks>
        /// <returns>O relatório completo com as possíveis alterações de situação de cada título cobrança</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>> ConciliarBoletosPendentesSync()
        {
            string url = ambienteSDK.URL.TrimEnd('/') + "/api/pay/conciliar/boleto/sinc";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoConciliacaoRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao conciliar boletos." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Executa o processo de conciliação de boletos pendentes, de forma assíncrona
        /// </summary>
        /// <remarks>
        /// 
        ///  # As ações esperadas são:
        ///  
        /// * Retorna httpStatusCode 200 (ok), para o cliente que fez a requisição. E continua o seguinte fluxo, de forma assíncrona:
        /// <para></para> 
        /// * Pesquisa os boletos pendentes no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Verifica seus estados na API em que foram registrados;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, atualiza seus estados no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, aciona o webhook de notificação de quitação.
        /// </remarks>
        /// <returns>httpStatusCode 200 (ok)</returns>
        public async Task<IPaySDKResultVM<string>> ConciliarBoletosPendentesAsync()
        {
            string url = ambienteSDK.URL.TrimEnd('/') + "/api/pay/conciliar/boleto/async";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<string>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao conciliar boletos." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        #endregion

        #region RELATÓRIOS

        /// <summary>
        /// Gera o boleto em formato html
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o HTML da transação.</returns>
        public async Task<IPaySDKResultVM<string>> GerarBoletoEmHtml(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/{idTransacao}/html";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<string>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao obter html do boleto." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        /// <summary>
        /// Gera o boleto em formato pdf
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o PDF da transação.</returns>
        public async Task<IPaySDKResultVM<string>> GerarBoletoEmPdf(string idTransacao)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + $"/{idTransacao}/pdf";

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<string>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<string>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao obter pdf do boleto." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        #endregion

        #region FUNÇÕES AUXILIARES

        private async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ExecuteGetAsync(string path)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + path;

            try
            {
                HttpResponseMessage response = await ExecutaGet(url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao realizar requisição GET." + " - "
                    + ex.PayGetAllInnerExceptionMessages() + "\n" + "Url: " + url + "\n");
            }
        }

        #endregion
    }
}