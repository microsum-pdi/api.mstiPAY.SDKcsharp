namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    public class PaySDKPagamentoCartaoOnlineRequisicaoViewModel : PaySDKPagamentoCartaoOnlineBaseViewModel
    {
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel() { }
        
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel(int? valor, 
                                                             string moeda, 
                                                             string pais,
                                                             string provedor, 
                                                             int? taxaDeServico, 
                                                             string descricao, 
                                                             int? parcelas,
                                                             string tipoParcelamento, 
                                                             bool? executarCaptura, 
                                                             bool? executarAutenticacao, 
                                                             bool? negociacaoDeCriptomoeda,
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