using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKCartaoPinpadUSBService : PaySDKHttpService, IPaySDKCartaoPinpadUSBService
    {
        public PaySDKCartaoPinpadUSBService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<dynamic>> BuscarOperacaoPorCodigoControle(string CodigoDeControle)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/operacao/cartao/pinpad/usb/operacoes/{CodigoDeControle}");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<dynamic>>(json);

                return GetResultVMFalhaConexaoAPI<dynamic>();  
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<dynamic>> BuscarReimpressao(PaySDKReimpressaoCartaoSaidaUSBViewModel entidade)
        {
            return await ExecutePostAsync("/api/recebeoperacao/cartao/pinpad/usb/reimpressao", entidade);
        }

        public async Task<PaySDKResultVM<dynamic>> BuscarUltimasOperacoes(PaySDKFiltroOperacoesCartaoViewModel entidade)
        {
            try
            {
                var URL = ambienteSDK.BuildUrl($"/api/operacao/cartao/pinpad/usb/operacoes");
                URL += $"?TipoDeOperacao={entidade.TipoDeOperacao}" +
                       $"&ResultadoOperacao={entidade.ResultadoOperacao}" +
                       $"&CodigoDeControle={entidade.CodigoDeControle}" +
                       $"&DataInicial={entidade.DataInicial}" +
                       $"&DataFinal={entidade.DataFinal}"   +
                       $"&ValorDaOperacao={entidade.ValorDaOperacao}";
                
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<dynamic>>(json);

                return GetResultVMFalhaConexaoAPI<dynamic>();  
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<dynamic>> ExecutarCancelamentoOperacao(PaySDKCancelamentoCartaoSaidaUSBViewModel entidade)
        {
            return await ExecutePostAsync("/api/recebeoperacao/cartao/pinpad/usb/cancelamento", entidade);
        }

        public async Task<PaySDKResultVM<dynamic>> ExecutarPagamento(PaySDKPagarCartaoSaidaUSBViewModel entidade)
        {
            return await ExecutePostAsync("/api/recebeoperacao/cartao/pinpad/usb/pagamento", entidade);   
        }

        private async Task<PaySDKResultVM<dynamic>> ExecutePostAsync<T>(string path, T entidade)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl(path);
                var response = await PostAsync(entidade, URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<dynamic>>(json);

                return GetResultVMFalhaConexaoAPI<dynamic>();  
            }
            catch
            {
                throw;
            }
        } 
    }
}