using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagamentoCartaoOnlineBaseViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Valor do Pedido (dois últimos caracteres representam os centavos)
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        public string Valor { get; set; }

        /// <summary>
        /// Moeda na qual o pagamento será feito (BRL)
        /// 
        /// <para>"BRL" => Real Brasileiro</para> 
        /// </summary>
        public string Moeda { get; set; }

        /// <summary>
        /// Pais na qual o pagamento será feito (BRL)
        /// </summary>
        public string Pais { get; set; }

        /// <summary>
        /// Define comportamento do meio de pagamento /NÃO OBRIGATÓRIO PARA CRÉDITO.
        /// 
        ///  <para>Ex.: "Cielo", "Bradesco", "Simulado", "VISA"</para> 
        /// </summary>
        public string Provedor { get; set; }

        /// <summary>
        /// URI para a qual o sistema de automação, deverá navegar, para execução da autenticação <para></para> 
        /// Obs.: Preenchido somente em transações de débito
        /// </summary>
        public string UrlAutenticacao { get; set; }

        /// <summary>
        /// URI para onde o usuário será redirecionado após o fim do pagamento <para></para> 
        /// Obs.: Deverá ser preenchido somente em transações de débito
        /// </summary>
        public string UrlRetornoAutenticacao { get; set; }

        /// <summary>
        /// Aplicável apenas para empresas aéreas. <para></para> 
        /// Montante do valor da autorização que deve ser destinado à taxa de serviço. <para></para> 
        /// Obs.: Esse valor não é adicionado ao valor da autorização.<para></para> 
        /// </summary>
        public string TaxaDeServico { get; set; }

        /// <summary>
        /// Descrição do software<para></para> 
        /// Texto impresso na fatura bancaria comprador<para></para> 
        /// Exclusivo para VISA/MASTER<para></para> 
        /// Não permite caracteres especiais
        /// </summary>
        public string Descricao { get; set; }

        /// <summary>
        /// Número de Parcelas
        /// </summary>
        public string Parcelas { get; set; }

        /// <summary>
        /// Tipo de parcelamento
        /// 
        /// <para>Loja (ByMerchant) ou Cartão (ByIssuer)</para> 
        /// </summary>
        public string TipoParcelamento { get; set; }

        /// <summary>
        /// Booleano que identifica que a autorização deve ser com captura automática
        /// </summary>
        public string ExecutarCaptura { get; set; }

        /// <summary>
        /// Define se o comprador será direcionado ao Banco emissor para autenticação do cartão
        /// </summary>
        public string ExecutarAutenticacao { get; set; }

        /// <summary>
        /// Deve ser enviado com valor “true” caso se trate de uma transação de compra ou venda de Criptomoeda
        /// </summary>
        public string NegociacaoDeCriptomoeda { get; set; }

        /// <summary>
        /// Informar o número do principal bilhete aéreo da transação
        /// </summary>
        public string NumeroBilheteAereo { get; set; }

        /// <summary>
        /// Informações do cartão de crédito
        /// </summary>
        public PaySDKCartaoCreditoViewModel Cartao { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes() { }
    }
}