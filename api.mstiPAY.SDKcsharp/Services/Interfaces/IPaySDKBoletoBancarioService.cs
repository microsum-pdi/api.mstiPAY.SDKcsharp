using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKBoletoBancarioService
    {
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoRequisicaoViewModel entidade);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string id);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPorID(string id);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPelaIntegradora(string id);
        Task<PaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancasPeloIntegrador(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoBoleto banco);
        Task<PaySDKResultVM<object>> GerarBoletoEmHtml(string id);
        Task<PaySDKResultVM<object>> GerarBoletoEmPdf(string id);
        Task<PaySDKResultVM<string>> ConcialiarBoletosSincrono();
        Task<PaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>> ConcialiarBoletosAssincrono();
    }
}