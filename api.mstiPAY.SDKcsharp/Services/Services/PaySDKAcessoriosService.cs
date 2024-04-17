using api.mstiEFD.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKAcessoriosService : PaySDKHttpService, IPaySDKAcessoriosService
    {
        public readonly PaySDKConfigAmbiente Ambiente;

        public PaySDKAcessoriosService(PaySDKConfigAmbiente ambiente): base(ambiente)
        {
            ValidaAmbiente(ambiente);
            Ambiente = ambiente;
        }

        public async Task<PaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarLinkDePagamento(List<PaySDKDadosPagamentoViewModel> dados)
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
        
        public async Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> DecodificaChaveDePagamento(string chaveDePagamento)
        {
            try
            {
                // # Cria uma propriedade no headers com a chave para decodificar.
                httpClient.AddHeaderContent("ChaveDePagamento", chaveDePagamento);

                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/chavedepagamento");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                // # Remove header da instância.
                httpClient.RemoveHeaderContent("ChaveDePagamento");

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKDadosPagamentoViewModel>>(json);
                
                return GetResultVMFalhaConexaoAPI<PaySDKDadosPagamentoViewModel>();
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> BuscaPagamentoPorIDFatura(string idfatura)
        {
            try
            {
                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/{idfatura}");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKDadosPagamentoViewModel>>(json);
                
                return GetResultVMFalhaConexaoAPI<PaySDKDadosPagamentoViewModel>();
            }
            catch
            {
                throw;
            }
        }
    }
}