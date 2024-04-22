using System.Security.Cryptography.X509Certificates;
using api.mstiEFD.SDK.csharp.Extensions;

namespace api.mstiPAY.SDK.csharp.Services.Shared
{
    public class PaySDKCertificadoService
    {
        public static X509Certificate2 getX509Certificate2(string CertificadoBase64, string Senha)
        {
            try
            {
                byte[] decodedByteArray = Convert.FromBase64String(CertificadoBase64);
                return new X509Certificate2(decodedByteArray, Senha);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao carregar certificado digital: " + ex.GetAllInnerExceptionMessage());
            }
        }
    }
}