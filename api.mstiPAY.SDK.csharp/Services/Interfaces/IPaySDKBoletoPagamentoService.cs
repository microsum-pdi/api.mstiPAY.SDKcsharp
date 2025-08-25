using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoPagamento;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKBoletoPagamentoService
    {
        /// <summary>
        /// Consulta boletos bancários de pagamento
        /// </summary>
        /// <param name="filtroBoletosPagamentos">Filtros para consulta dos Boletos Pagamentos.</param>
        /// <returns>ResultVM com os dados dos Boletos Pagamentos.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoPagamentoRespostaVM>> ObterPagamentos(PaySDKBoletoPagamentoFiltroVM filtroBoletosPagamentos);
    }
}
