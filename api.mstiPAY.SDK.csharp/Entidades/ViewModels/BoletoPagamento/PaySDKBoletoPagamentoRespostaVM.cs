using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoPagamento
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoPagamentoRespostaVM
    {
        /// <summary>
        /// Número do documento 
        /// </summary>
        public string NumeroDocumento { get; set; }

        /// <summary>
        /// Nosso número do boleto
        /// </summary>
        public string NossoNumero { get; set; }

        /// <summary>
        /// Linha digitável do boleto
        /// </summary>
        public string LinhaDigitavel { get; set; }

        /// <summary>
        /// Data de vencimento. Formato: "yyyy-MM-dd".
        /// </summary>
        public string DataVencimento { get; set; }

        /// <summary>
        /// Data limite de pagamento. Formato: "yyyy-MM-dd".
        /// </summary>
        public string DataPagamentoLimite { get; set; }

        /// <summary>
        /// Valor nominal/declarado no boleto (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        public string Valor { get; set; }

        /// <summary>
        /// Nome do Beneficiário
        /// </summary>
        public string BeneficiarioNome { get; set; }

        /// <summary>
        /// CPF ou CNPJ do beneficiário
        /// </summary>
        public string BeneficiarioNumeroDocumento { get; set; }
    }
}

