using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKBoletoBancarioService : PaySDKHttpService, IPaySDKBoletoBancarioService
    {
        public PaySDKBoletoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        /// <summary>
        /// Atualizar os dados do boleto gerado previamente.
        /// </summary>
        /// <param name="entidade">Novos dados para atualizar o boleto de cobrança.</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl("/api/pagar/boleto");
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
        /// Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto.
        /// </summary>
        /// <param name="id">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto/{id}");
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
        /// Gera um boleto de cobrança.
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar o boleto de cobrança.</param>
        /// <returns>ResultVM com o dados gerado da operação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoRequisicaoViewModel entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto");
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
        /// Solicita à API uma transação pelo ID, onde o retorno será um HTML.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o HTML da transação.</returns>
        public async Task<IPaySDKResultVM<object>> GerarBoletoEmHtml(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto/{id}/html");
                var response = await GetAsync(URL);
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
        /// Solicita à API uma transação pelo ID, onde o retorno será um PDF.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o PDF da transação.</returns>
        public async Task<IPaySDKResultVM<object>> GerarBoletoEmPdf(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto/{id}/pdf");
                var response = await GetAsync(URL);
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
        /// Realiza um busca de boletos gerados previamente utilizando o ID da transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPorID(string id)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/{id}");
        }

        /// <summary>
        /// Busca transação efetuada com uma determidada integradora.
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações efetuadas com integradora selecionada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPelaIntegradora(string id)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/{id}/integradora");
        }

        /// <summary>
        /// Lista todas as transações paginada.
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define um quais tipo de transações deseja listar.</param>
        /// <param name="limite">Define quando registro buscar por requisição.</param>
        /// <param name="intervalo">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0)
        {
            var URL = $"/api/pagar/boleto?ambiente={ambiente}&situacao={situacao}&limit={limite}&skip={intervalo}";
            return await ExecuteGetAsync(URL);
        }

        /// <summary>
        /// Lista as transações efetuadas em determidada integradora.
        /// </summary>
        /// <param name="ambiente">Ambiente que seja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações que deseja listar.</param>
        /// <param name="banco">Define qual banco deseja pesquisar.</param>
        /// <returns>ResultVm com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancasPeloIntegrador(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoBoleto banco)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/integradora?ambiente={ambiente}&situacao={situacao}&banco={banco}");
        }

        /// <summary>
        /// Realiza um busca de boletos gerados previamente utilizando o ID da fatura.
        /// </summary>
        /// <param name="idfatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        public async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/fatura/{idfatura}");
        }

        private async Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ExecuteGetAsync(string path)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await GetAsync(URL);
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
    }
}