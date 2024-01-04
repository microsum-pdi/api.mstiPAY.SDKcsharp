using api.mstiEFD.SDKcsharp.Extensions;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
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

        public async Task<PaySDKResultVM<PaySDKLinkPagamentoViewModel>> GerarLinkDePagamento(PaySDKDadosPagamentoViewModel dados)
        {
            try
            {
                var URL      = Ambiente.BuildUrl("/api/accessorios/gerarlinkdepagamento");
                var response = await PostAsync(dados, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKLinkPagamentoViewModel>>(json);
                
                return new PaySDKResultVM<PaySDKLinkPagamentoViewModel>()
                    .WithStatusCode(EHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }
        
        public async Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> ChaveDePagamento(string chaveDePagamento)
        {
            try
            {
                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/chavedepagamento/{chaveDePagamento}");
                var response = await httpClient.AddHeaderContent("ChaveDePagamento", chaveDePagamento).GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKDadosPagamentoViewModel>>(json);
                
                return new PaySDKResultVM<PaySDKDadosPagamentoViewModel>()
                    .WithStatusCode(EHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<PaySDKDadosPagamentoViewModel>> BuscaPagamentoPorID(string idfatura)
        {
            try
            {
                var URL      = Ambiente.BuildUrl($"/api/accessorios/linkdepagamento/{idfatura}");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKDadosPagamentoViewModel>>(json);
                
                return new PaySDKResultVM<PaySDKDadosPagamentoViewModel>()
                    .WithStatusCode(EHttpStatusCode.ServiceUnavailable)
                    .WithMessage(PaySDKDicionario.FALHA_DE_CONEXAO_API);
            }
            catch
            {
                throw;
            }
        }
    }
}