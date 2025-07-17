using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagamentoCartaoOnlineRespostaViewModel : PaySDKPagamentoCartaoOnlineBaseViewModel
    {
        /// <summary>
        /// Número da autorização, identico ao NSU
        /// </summary>
        public string NumeroAutorizacao { get; set; }

        /// <summary>
        /// Id da transação na adquirente
        /// </summary>
        public string IdTransacaoAdquirente { get; set; }

        /// <summary>
        /// Código de autorização
        /// </summary>
        public string CodigoAutorizacao { get; set; }

        /// <summary>
        /// Texto que será impresso na fatura bancaria do portador - Disponivel apenas para VISA/MASTER - nao permite caracteres especiais
        /// </summary>
        public string DescricaoSoftware { get; set; }

        /// <summary>
        /// Campo Identificador do Pedido
        /// </summary>
        public string IdPedido { get; set; }

        /// <summary>
        /// Eletronic Commerce Indicator. Representa o quão segura é uma transação
        /// </summary>
        public string IndicadorSeguranca { get; set; }

        /// <summary>
        /// Status do pagamento de acordo com a integradora
        /// </summary>
        public string Situacao { get; set; }

        /// <summary>
        /// Data de recebimento da transação da integradora
        /// </summary>
        public string DataRecebimento { get; set; }

        /// <summary>
        /// Valor capturado referente à transação
        /// </summary>
        public string ValorCapturado { get; set; }

        /// <summary>
        /// Data em que o valor da transação foi capturado
        /// </summary>
        public string DataCaptura { get; set; }

        /// <summary>
        /// Código de retorno da Adquirência
        /// </summary>
        public string CodigoRetornoAdquirencia { get; set; }

        /// <summary>
        /// Mensagem de retorno da Adquirência
        /// </summary>
        public string MensagemRetornoAdquirencia { get; set; }

        /// <summary>
        /// Caso ocorra algum erro durante a autorização (status Não Finalizada - “0”), a resposta incluirá o campo “TentaCancelarAutomaticamente” como true.
        /// Neste caso, a transação será sondada automaticamente, e caso tenha sido autorizada será cancelada automaticamente.
        /// Esta funcionalidade deverá estar habilitada para loja. (Para habilitar, entre em contato com o suporte técnico da integradora)
        /// </summary>
        public bool TentaCancelarAutomaticamente { get; set; }

        /// <summary>
        /// O PAR(payment account reference) é o número que associa diferentes tokens a um mesmo cartão.
        /// Será retornado pelas bandeiras Master e Visa e repassado para os clientes do e-commerce Cielo.
        /// Caso a bandeira não envie a informação o campo não será retornado
        /// </summary>
        public string ReferenciaContaPagamento { get; set; }
    }
}