using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKDadosClienteViewModel
    {
        /// <summary>
        /// Código sequencial do cliente
        /// </summary>
        public string Codigo { get; set; }
        public string CodigoRevenda { get; set; }
        public EPaySDKPessoa Pessoa { get; set; }
        public string NomeRazaoSocial { get; set; }
        public string ApelidoFantasia { get; set; }
        public EPaySDKContribuinte Contribuinte { get; set; }
        public string DI { get; set; }
        public PaySDKEnderecoViewModel Endereco { get; set; }
        public PaySDKContatos Contatos { get; set; }
        public string CPFCNPJ { get; set; }
        public string IE { get; set; }
        public string IM { get; set; }
        public ICollection<PaySDKClienteTokenViewModel> Tokens { get; set; }
        public PaySDKClienteCertificadoViewModel Certificado { get; set; }
        public string LogotipoB64 { get; set; }
        public PaySDKAPIDFeViewModel DFE { get; set; }
        public PaySDKAPIPayViewModel PAY { get; set; }
        public PaySDKAPITaxViewModel TAX { get; set; }
        public PaySDKAPIHubViewModel HUB { get; set; }
        public PaySDKAPIEFDViewModel EFD { get; set; }

        public string GetCpfOrCnpj()
        {
            if (!string.IsNullOrEmpty(CPFCNPJ))
            {
                return CPFCNPJ.SomenteNumeros();
            }
            else
            {
                return "";
            }
        }

        public bool IsCodigoRevendaValido()
        {
            if (string.IsNullOrEmpty(CodigoRevenda) || string.IsNullOrWhiteSpace(CodigoRevenda))
                return false;
            else
                return true;
        }
    }
}