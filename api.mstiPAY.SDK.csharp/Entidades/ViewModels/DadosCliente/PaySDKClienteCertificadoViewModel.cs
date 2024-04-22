using System.Security.Cryptography.X509Certificates;
using api.mstiPAY.SDK.csharp.Resources;
using api.mstiPAY.SDK.csharp.Services.Shared;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    /// <summary>
    /// Construtor acionado ao incluir/atualizar o certificado digital da empresa
    /// </summary>
    /// <param name="certificadoDigital"></param>
    /// <param name="senhaCertificado"></param>
    public class PaySDKClienteCertificadoViewModel
    {
        /// <summary>
        /// Representação base64 do certificado digital
        /// </summary>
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

        /// <summary>
        /// Construtor acionado ao incluir/atualizar o certificado digital da empresa
        /// </summary>
        /// <param name="certificadoDigital"></param>
        /// <param name="senhaCertificado"></param>
        public PaySDKClienteCertificadoViewModel(IFormFile certificadoDigital, string senhaCertificado)
        {
            CertificadoBase64 = PaySDKFileServices.getBase64(certificadoDigital);
            X509Certificate2 certificado = PaySDKCertificadoService.getX509Certificate2(CertificadoBase64, senhaCertificado);

            if (certificado == null)
            {
                throw new Exception(PaySDKDicionario.ERRO_AO_GERAR_CERTIFICADO);
            }

            Nome = certificado.Subject;
            Senha = senhaCertificado;
            Validade = certificado.GetExpirationDateString();
        }

        /// <summary>
        /// Construtor para ser utilizado ao recuperar o certificado digital do banco de dados
        /// </summary>
        /// <param name="CertificadoBase64"></param>
        /// <param name="Nome"></param>
        /// <param name="Senha"></param>
        /// <param name="Validade"></param>
        [JsonConstructor]
        public PaySDKClienteCertificadoViewModel(string CertificadoBase64, string Nome, string Senha, string Validade)
        {
            this.CertificadoBase64 = CertificadoBase64;
            this.Nome = Nome;
            this.Senha = Senha;
            this.Validade = Validade;
        }

        public PaySDKClienteCertificadoViewModel(){}

        public PaySDKDadosClienteCertificadoViewModel ToPaySDKDadosClienteCertificadoViewModel()
        {
            return new PaySDKDadosClienteCertificadoViewModel
            {
                Nome              = Nome,
                Senha             = Senha,
                Validade          = Validade,
                CertificadoBase64 = CertificadoBase64
            };
        }

        
    }
}