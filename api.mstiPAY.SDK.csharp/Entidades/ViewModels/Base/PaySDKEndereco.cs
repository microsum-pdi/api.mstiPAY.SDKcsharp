using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKEndereco: PaySDKNotificavel
    {
        /// <summary>
        /// Logradouro do endereço
        /// </summary>
        public string Logradouro { get; set; }

        /// <summary>
        /// Número do endereço
        /// </summary>
        public string Numero { get; set; }

        /// <summary>
        /// Complemento do endereço
        /// </summary>
        public string Complemento { get; set; }

        /// <summary>
        /// Bairro do endereço
        /// </summary>
        public string Bairro { get; set; }

        /// <summary>
        /// Codigo da cidade do endereço
        /// </summary>
        public string CidadeCodigo { get; set; }

        /// <summary>
        /// Descrição da cidade do endereço
        /// </summary>
        public string CidadeDescricao { get; set; }

        /// <summary>
        /// Descrição da UF do endereço
        /// </summary>
        public string UFDescricao { get; set; }

        /// <summary>
        /// Código da UF
        /// </summary>
        public string UFCodigo { get; set; }

        /// <summary>
        /// CEP do endereço
        /// </summary>
        public string CEP { get; set; }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            
        }
    }
}
