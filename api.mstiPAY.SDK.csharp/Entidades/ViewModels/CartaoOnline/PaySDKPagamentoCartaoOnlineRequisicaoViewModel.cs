using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagamentoCartaoOnlineRequisicaoViewModel : PaySDKPagamentoCartaoOnlineBaseViewModel
    {
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel() { }
        
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel(string valor, 
                                                             string moeda, 
                                                             string pais,
                                                             string provedor, 
                                                             string taxaDeServico, 
                                                             string descricao, 
                                                             string parcelas,
                                                             string tipoParcelamento, 
                                                             string executarCaptura, 
                                                             string executarAutenticacao, 
                                                             string negociacaoDeCriptomoeda,
                                                             string numeroBilheteAereo, 
                                                             PaySDKCartaoCreditoViewModel cartao)
        {
            Valor                   = valor;
            Moeda                   = moeda;
            Pais                    = pais;
            Provedor                = provedor;
            TaxaDeServico           = taxaDeServico;
            Descricao               = descricao;
            Parcelas                = parcelas;
            TipoParcelamento        = tipoParcelamento;
            ExecutarCaptura         = executarCaptura;
            ExecutarAutenticacao    = executarAutenticacao;
            NegociacaoDeCriptomoeda = negociacaoDeCriptomoeda;
            NumeroBilheteAereo      = numeroBilheteAereo;
            Cartao                  = cartao;
        }
    }
}