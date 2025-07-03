using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKBoletoBancarioService : PaySDKHttpService, IPaySDKBoletoBancarioService
    {
        public PaySDKBoletoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        #region OPERAÇÕES

        /// <summary>
        /// Registra um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar o boleto de cobrança.</param>
        /// <returns>ResultVM com o dados gerado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/boleto");
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Atualiza um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="entidade">Novos dados para atualizar o boleto de cobrança.</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/boleto");
                var response = await PutAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();
            }
            catch
            {
                throw;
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
            var URL = $"/api/boleto?ambiente={ambiente}&situacao={situacao}&limit={limite}&skip={intervalo}";
            return await ExecuteGetAsync(URL);
        }

        /// <summary>
        /// Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto
        /// </summary>
        /// <param name="id">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/boleto/{id}");
                var response = await PutAsync(new PaySDKBoletoRespostaViewModel(), URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Retorna o resultado do processamento de um registro de cobrança salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobranca(string id)
        {
            return await ExecuteGetAsync($"/api/boleto/{id}");
        }
        
        /// /// <summary>
        /// Pesquisa um boleto de cobrança através no número da fatura
        /// </summary>
        /// <param name="idfatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecuteGetAsync($"/api/boleto/fatura/{idfatura}");
        }

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de um registro de cobrança, no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações efetuadas com integradora selecionada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobrancaAmbienteProcessamento(string id)
        {
            return await ExecuteGetAsync($"/api/boleto/{id}/integradora");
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
            try
            {
                var URL = ambienteSDK.BuildUrl($"/api/boleto/integradora?ambiente={ambiente}&situacao={situacao}&banco={banco}");
                var response = await ExecutaGet(URL);
                var json = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>();
            }
            catch
            {
                throw;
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
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ConciliarBoletosPendentesSync()
        {
            return await ExecuteGetAsync($"/api/conciliar/boleto/sinc");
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
        public async Task<EPaySDKHttpStatusCode> ConciliarBoletosPendentesAsync()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/conciliar/boleto/async");
                var response = await ExecutaGet(URL);

                return (EPaySDKHttpStatusCode)response.StatusCode;
            }
            catch
            {
                throw;
            }
        }

        #endregion

        #region RELATÓRIOS

        /// <summary>
        /// Gera o boleto em formato html
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o HTML da transação.</returns>
        public async Task<IPaySDKResultVM<object>> GerarBoletoEmHtml(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/boleto/{id}/html");
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return new PaySDKResultVM<object>().WithData(json);

                return GetResultVMFalhaConexaoAPI<object>();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gera o boleto em formato pdf
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o PDF da transação.</returns>
        public async Task<IPaySDKResultVM<object>> GerarBoletoEmPdf(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/boleto/{id}/pdf");
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return new PaySDKResultVM<object>().WithData(json);

                return GetResultVMFalhaConexaoAPI<object>();
            }
            catch
            {
                throw;
            }
        }

        #endregion

        #region FUNÇÕES AUXILIARES

        private async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ExecuteGetAsync(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKBoletoRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }

        #endregion
    }
}