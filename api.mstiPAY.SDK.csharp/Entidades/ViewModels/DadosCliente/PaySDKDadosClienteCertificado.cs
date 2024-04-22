namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKDadosClienteCertificadoViewModel
    {
        public string CertificadoBase64 { get; set; }

        /// <summary>
        /// Nome do certificado digital
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Senha do certificado digital
        /// </summary>
        public string Senha { get; set; }

        /// <summary>
        /// Data de validade do certificado digital 
        /// </summary>
        public string Validade { get; set; }
    }
}