using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Shared;
using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Services.Services
{
    public class PaySDKBoletoBancarioService : PaySDKHttpService, IPaySDKBoletoBancarioService
    {
        public PaySDKBoletoBancarioService(PaySDKConfigAmbiente ambiente) : base(ambiente)
        {
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade)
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

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string id)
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

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoRequisicaoViewModel entidade)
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

        public async Task<PaySDKResultVM<object>> GerarBoletoEmHtml(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto/{id}/html");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<object>>(json);

                return GetResultVMFalhaConexaoAPI<object>();
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<object>> GerarBoletoEmPdf(string id)
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/pagar/boleto/{id}/pdf");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<object>>(json);

                return GetResultVMFalhaConexaoAPI<object>();
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPorID(string id)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/{id}");
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPelaIntegradora(string id)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/{id}/integradora");
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0)
        {
            var URL = $"/api/pagar/boleto?ambiente={ambiente}&situacao={situacao}&limit={limite}&skip={intervalo}";
            return await ExecuteGetAsync(URL);
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancasPeloIntegrador(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoBoleto banco)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/integradora?ambiente={ambiente}&situacao={situacao}&banco={banco}");
        }

        public async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura)
        {
            return await ExecuteGetAsync($"/api/pagar/boleto/fatura/{idfatura}");
        }

        public async Task<PaySDKResultVM<string>> ConcialiarBoletosSincrono()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/conciliar/boleto/sinc");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<string>>(json);

                return GetResultVMFalhaConexaoAPI<string>();
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>> ConcialiarBoletosAssincrono()
        {
            try
            {
                var URL      = ambienteSDK.BuildUrl($"/api/conciliar/boleto/async");
                var response = await GetAsync(URL);
                var json     = await response.Content.ReadAsStringAsync();

                if(!string.IsNullOrEmpty(json))
                    return JsonConvert.DeserializeObject<PaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>>(json);

                return GetResultVMFalhaConexaoAPI<PaySDKBoletoConciliacaoRespostaViewModel>();
            }
            catch
            {
                throw;
            }
        }

        private async Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> ExecuteGetAsync(string path)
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