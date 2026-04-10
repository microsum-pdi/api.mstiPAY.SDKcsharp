using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Acessorios;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Acessorios;
using api.mstiPAY.SDKcsharp.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKAcessoriosService : PaySDKHttpService, IPaySDKAcessoriosService
    {
        private const string URL_ENDPOINT = "/pay/api/acessorios";

        public PaySDKAcessoriosService(PaySDKConfigAmbiente ambiente): base(ambiente)
        {
        }

        /// <summary>
        /// Gera uma lista de links de pagamento (Fatura)
        /// </summary>
        /// <param name="dados">Lista de dados para gerar os links de pagamento.</param>
        /// <returns>ResulVM com a lista de links gerados.</returns>
        public async Task<IPaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarCobranca(List<PaySDKDadosPagamentoViewModel> dados)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/gerarlinkdepagamento";

            try
            {
                HttpResponseMessage response = await PostAsync(dados, url);

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKLinkPagamentoViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<PaySDKLinkPagamentoViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao gerar cobrança link de pagamento."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Decodifica a chave de pagamento e retorna as informações para gerar um novo pagamento
        /// </summary>
        /// <param name="chaveDePagamento">Chave que deseja decodificar.</param>
        /// <returns>ResultVM com os dados contidos na chave de pagamento.</returns>
        public async Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPelaChaveDePagamento(string chaveDePagamento)
        {
            string url = ambienteSDK.URL.TrimEnd('/') + URL_ENDPOINT + "/linkdepagamento/chavedepagamento";

            try
            {
                // # Cria uma propriedade no headers com a chave para decodificar.
                _httpClient.AddHeaderContent("ChaveDePagamento", chaveDePagamento);

                HttpResponseMessage response = await ExecutaGet(url);

                // # Remove header da instância.
                _httpClient.RemoveHeaderContent("ChaveDePagamento");

                var resposta = JsonConvert.DeserializeObject<PaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>>(await response.Content.ReadAsStringAsync());

                if (resposta == null)
                    return GetResultVMFalhaConexaoAPI<DadosPagamentoComTokenEComResumoPagamentoViewModel>();

                return resposta;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no serviço do SDK da api.Pay ao obter pagamento pela Chave de Pagamento."
                     + "\nUrl: " + url
                     + "\nErro: " + ex.PayGetAllInnerExceptionMessages());
            }
        }

        /// <summary>
        /// Retorna o pagamento, através do id da fatura
        /// </summary>
        /// <param name="idfatura">ID da fatura que deseja buscar</param>
        /// <returns>ResultVM com os dados de pagamento.</returns>
        public async Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPeloIdDaFatura(string idfatura)
        {
            return await ExecuteGetPadrao<DadosPagamentoComTokenEComResumoPagamentoViewModel>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/linkdepagamento/{idfatura}");
        }

        /// <summary>
        /// Retorna o link administrativo do checkout com os dados criptogrados da sessão administrativa
        /// </summary>
        public async Task<IPaySDKResultVM<PaySDKLinkAdministrativoViewModel>> ObterLinkAdministrativo()
        {
            return await ExecuteGetPadrao<PaySDKLinkAdministrativoViewModel>($"{ambienteSDK.URL.TrimEnd('/')}{URL_ENDPOINT}/linkadministrativo");
        }
    }
}