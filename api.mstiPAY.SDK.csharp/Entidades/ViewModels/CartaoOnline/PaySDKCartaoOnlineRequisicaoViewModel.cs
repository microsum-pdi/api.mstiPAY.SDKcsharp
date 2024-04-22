using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    public class PaySDKTransacaoCartaoOnlineRequisicaoViewModel : PaySDKCartaoOnlineBaseViewModel
    {
        /// <summary>
        /// Informações do pagamento
        /// </summary>
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel Pagamento { get; set; }

        public PaySDKTransacaoCartaoOnlineRequisicaoViewModel() { }

        public PaySDKTransacaoCartaoOnlineRequisicaoViewModel(EPaySDKCartaoOnlineIntegradora? integradora, 
                                                     string numeroPedidoVenda, 
                                                     PaySDKDadosClienteCartaoOnlineViewModel cliente, 
                                                     PaySDKPagamentoCartaoOnlineRequisicaoViewModel pagamento)
        {
            Integradora       = integradora;
            NumeroPedidoVenda = numeroPedidoVenda;
            Cliente           = cliente;
            Pagamento         = pagamento;
        }

    }
}