using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Acessorios;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Services
{
    public class PaySDKAcessoriosService : PaySDKHttpService, IPaySDKAcessoriosService
    {
        public readonly PaySDKConfigAmbiente Ambiente;

        public PaySDKAcessoriosService(PaySDKConfigAmbiente ambiente): base(ambiente)
        {
            ValidaAmbiente(ambiente);
            Ambiente = ambiente;
        }

        /// <summary>
        /// Gera uma lista de links de pagamento (Fatura)
        /// </summary>
        /// <param name="dados">Lista de dados para gerar os links de pagamento.</param>
        /// <returns>ResulVM com a lista de links gerados.</returns>
        public async Task<IPaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarCobranca(List<PaySDKDadosPagamentoViewModel> dados)
        {
            try
            {
                var URL      = Ambiente.BuildUrl("/api/accessorios/gerarlinkdepagamento");
                var response = await PostAsync(dados, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKLinkPagamentoViewModel>>(json);
                
                return GetResultVMFalhaConexaoAPI<PaySDKLinkPagamentoViewModel>();
            }
            catch
            {
                throw;
            }
        }
        
         /// <summary>
        /// Decodifica a chave de pagamento e retorna as informações para gerar um novo pagamento
        /// </summary>
        /// <param name="chaveDePagamento">Chave que deseja decodificar.</param>
        /// <returns>ResultVM com os dados contidos na chave de pagamento.</returns>
        public async Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPelaChaveDePagamento(string chaveDePagamento)
        {
            try
            {
                // # Cria uma propriedade no headers com a chave para decodificar.
                _httpClient.AddHeaderContent("ChaveDePagamento", chaveDePagamento);

                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/chavedepagamento");
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                // # Remove header da instância.
                _httpClient.RemoveHeaderContent("ChaveDePagamento");

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>>(json);
                
                return GetResultVMFalhaConexaoAPI<DadosPagamentoComTokenEComResumoPagamentoViewModel>();
            }
            catch
            {
                throw;
            }
        }

       /// <summary>
        /// Retorna o pagamento, através do id da fatura
        /// </summary>
        /// <param name="idfatura">ID da fatura que deseja buscar</param>
        /// <returns>ResultVM com os dados de pagamento.</returns>
        public async Task<IPaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>> ObterPagamentoPeloIdDaFatura(string idfatura)
        {
            try
            {
                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/{idfatura}");
                var response = await ExecutaGet(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<DadosPagamentoComTokenEComResumoPagamentoViewModel>>(json);
                
                return GetResultVMFalhaConexaoAPI<DadosPagamentoComTokenEComResumoPagamentoViewModel>();
            }
            catch
            {
                throw;
            }
        }
    }
}