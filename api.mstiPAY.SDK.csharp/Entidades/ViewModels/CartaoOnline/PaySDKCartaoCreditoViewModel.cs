using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKCartaoCreditoViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Número do Cartão do Comprador
        /// </summary>
        public string Numero { get; set; }

        /// <summary>
        /// Nome do titular, exatamente como impresso no cartão
        /// </summary>
        public string NomeTitular { get; set; }

        /// <summary>
        /// Data de validade do cartão (mm/yy)
        /// 
        /// <para>Ex.: "12/30"</para>
        /// </summary>
        public string Validade { get; set; }

        /// <summary>
        /// Código de segurança impresso no verso do cartão
        /// </summary>
        public string CodigoSeguranca { get; set; }

        /// <summary>
        /// Booleano que identifica se o cartão será salvo para gerar o CardToken
        /// </summary>
        public bool? SalvarCartao { get; set; }

        /// <summary>
        /// Bandeira do cartão (Visa / Master / Amex / Elo / Aura / JCB / Diners / Discover / Hipercard / Hiper)
        /// </summary>
        public string Bandeira { get; set; }

        /// <summary>
        /// Token do cartão, salvo no ambiente da autorizadora.
        /// Poderá ser utilizado posteriormente para novas transações sem informar os dados completos do cartão
        /// </summary>
        public string Token { get; set; }

        public PaySDKCartaoCreditoViewModel()
        {                
        }

        public PaySDKCartaoCreditoViewModel(string numero, string nomeTitular, string validade, string codigoSeguranca, bool? salvarCartao, string bandeira, string token)
        {
            Numero = numero;
            NomeTitular = nomeTitular;
            Validade = validade;
            CodigoSeguranca = codigoSeguranca;
            SalvarCartao = salvarCartao;
            Bandeira = bandeira;
            Token = token;

            // As validações são diferentes para as transações de crédito e de débito.
            // Por isso não foram executadas neste local, mas sim nos serviços de criação de cada tipo de transação (Crédito e Débido (CartaoOnlineServices.cs))
        }

        public override void ExecutaValidacoes()
        {
            return;
        }
    }
}