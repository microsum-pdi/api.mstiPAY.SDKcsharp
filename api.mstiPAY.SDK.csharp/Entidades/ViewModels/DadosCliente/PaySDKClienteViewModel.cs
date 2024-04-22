using api.mstiEFD.SDK.csharp.Extensions;
using api.mstiPAY.SDK.csharp.Entidades.Enums;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKClienteViewModel
    {
        public string Id { get; set; }

        /// <summary>
        /// Código sequencial do cliente
        /// </summary>
        public string Codigo { get; set; }

        public string CodigoRevenda { get; set; }

        public string NomeRazaoSocial { get; set; }

        public PaySDKEnderecoViewModel Endereco { get; set; } = new();

        public PaySDKContatos Contatos { get; set; } = new();

        public string CPFCNPJ { get; set; }

        public string IE { get; set; }

        public string IM { get; set; }

        public EPaySDKPessoa Pessoa { get; set; }

        public string ApelidoFantasia { get; set; }

        public EPaySDKContribuinte Contribuinte { get; set; }

        public string DI { get; set; }

        public ICollection<PaySDKClienteTokenViewModel> Tokens { get; set; } = new List<PaySDKClienteTokenViewModel>();

        public PaySDKClienteCertificadoViewModel Certificado { get; set; } = new();

        public string LogotipoB64 { get; set; }

        public PaySDKAPIDFeViewModel DFE { get; set; } = new();

        public PaySDKAPIPayViewModel PAY { get; set; } = new();

        public PaySDKAPITaxViewModel TAX { get; set; } = new();

        public PaySDKAPIHubViewModel HUB { get; set; } = new();

        public PaySDKAPIEFDViewModel EFD { get; set; } = new();

        public string NomeRevenda { get; set; }

        public string ApelidoRevenda { get; set; }

        public string GetFirstToken()
        {
            var token = Tokens.Where(t => t.Revogacao > DateTime.Today).FirstOrDefault();

            if (token == null) return "";
            return token.HashToken;
        }

        public void SetListToken(ICollection<PaySDKClienteTokenViewModel> tokenVMs)
        {
            Tokens = tokenVMs;
        }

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
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public PaySDKDadosClienteViewModel ToClientVMPack()
        {
            PaySDKDadosClienteViewModel clienteVMPack = new()
            {
                Codigo          = Codigo,
                CodigoRevenda   = CodigoRevenda,
                NomeRazaoSocial = NomeRazaoSocial,
                Endereco        = Endereco,
                Contatos        = Contatos,
                CPFCNPJ         = CPFCNPJ,
                IE              = IE,
                IM              = IM,
                Pessoa          = Pessoa,
                ApelidoFantasia = ApelidoFantasia,
                Contribuinte    = Contribuinte,
                DI              = DI,
                LogotipoB64     = LogotipoB64,
                Tokens          = Tokens,
                Certificado     = Certificado,
                DFE             = DFE,
                PAY             = PAY,
                TAX             = TAX,
                HUB             = HUB,
                EFD             = EFD
            };

            return clienteVMPack;
        }
    }
}