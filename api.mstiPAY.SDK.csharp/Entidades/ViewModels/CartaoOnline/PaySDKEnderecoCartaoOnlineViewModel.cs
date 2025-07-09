using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKEnderecoCartaoOnlineViewModel
    {
        /// <summary>
        /// Endereço de contato do comprador
        /// </summary>
        public string Rua { get; set; }

        /// <summary>
        /// Número endereço de contato do comprador
        /// </summary>
        public string Numero { get; set; }

        /// <summary>
        /// Complemento do endereço de contato do Comprador
        /// </summary>
        public string Complemento { get; set; }

        /// <summary>
        /// CEP do endereço de contato do comprador
        /// </summary>
        public string CEP { get; set; }

        /// <summary>
        /// Cidade do endereço de contato do comprador
        /// </summary>
        public string Cidade { get; set; }

        /// <summary>
        /// Estado do endereço de contato do comprador
        /// </summary>
        public string UF { get; set; }

        /// <summary>
        /// Pais do endereço de contato do comprador
        /// </summary>
        public string Pais { get; set; }

        /// <summary>
        /// Bairro do endereço de contato do comprador
        /// </summary>
        public string Bairro { get; set; }

        public PaySDKEnderecoCartaoOnlineViewModel()
        {
               
        }

        public PaySDKEnderecoCartaoOnlineViewModel(string rua, string numero, string complemento, string cEP, string cidade, string uF, string pais, string bairro)
        {
            Rua         = rua;
            Numero      = numero;
            Complemento = complemento;
            CEP         = cEP;
            Cidade      = cidade;
            UF          = uF;
            Pais        = pais;
            Bairro      = bairro;
        }
    }
}