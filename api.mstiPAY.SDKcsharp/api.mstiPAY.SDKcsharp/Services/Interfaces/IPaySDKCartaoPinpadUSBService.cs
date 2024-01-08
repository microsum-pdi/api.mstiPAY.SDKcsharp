using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKCartaoPinpadUSBService
    {
        /// <summary>
        /// Faz solicitação de pagamento via pinpad usb
        /// </summary>
        Task<PaySDKResultVM<dynamic>> ExecutarPagamento(PaySDKPagarCartaoSaidaUSBViewModel entidade);
        
        /// <summary>
        /// Faz solicitação de cancelamento via pinpad usb
        /// </summary>
        Task<PaySDKResultVM<dynamic>> ExecutarCancelamentoOperacao(PaySDKCancelamentoCartaoSaidaUSBViewModel entidade);
        
        /// <summary>
        /// Faz solicitação de reimpressao via pinpad usb
        /// </summary>
        Task<PaySDKResultVM<dynamic>> BuscarReimpressao(PaySDKReimpressaoCartaoSaidaUSBViewModel entidade);
        
        /// <summary>
        /// Busca operações baseado em filtros
        /// </summary>
        Task<PaySDKResultVM<dynamic>> BuscarUltimasOperacoes(PaySDKFiltroOperacoesCartaoViewModel entidade);
        
        /// <summary>
        /// Retorna uma operação pelo código de controle
        /// </summary>
        Task<PaySDKResultVM<dynamic>> BuscarOperacaoPorCodigoControle(string CodigoDeControle);
    }
}