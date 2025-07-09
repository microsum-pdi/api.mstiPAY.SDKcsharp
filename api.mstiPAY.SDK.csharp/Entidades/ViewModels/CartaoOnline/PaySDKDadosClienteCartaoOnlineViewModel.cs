using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDadosClienteCartaoOnlineViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Nome do Comprador
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Status de cadastro do comprador na loja (NEW / EXISTING)
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Email do Comprador
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Data de nascimento do comprador (yyyy-MM-dd)
        /// </summary>
        public string DataNascimento { get; set; }

        /// <summary>
        /// Número do RG, CPF ou CNPJ do Cliente
        /// </summary>
        public string NumeroDocumento { get; set; }

        /// <summary>
        /// Tipo de documento de identificação do comprador (CFP/CNPJ)
        /// </summary>
        public string TipoDocumento { get; set; }

        /// <summary>
        /// Endereço do comprador
        /// </summary>
        public PaySDKEnderecoCartaoOnlineViewModel Endereco { get; set; }

        /// <summary>
        /// Endereço para a entrega da compra
        /// </summary>
        public PaySDKEnderecoCartaoOnlineViewModel EnderecoEntrega { get; set; }

        public PaySDKDadosClienteCartaoOnlineViewModel()
        {
            
        }

        public PaySDKDadosClienteCartaoOnlineViewModel(string nome, 
                                                       string status, 
                                                       string email, 
                                                       string dataNascimento, 
                                                       string numeroDocumento, 
                                                       string tipoDocumento,
                                                       PaySDKEnderecoCartaoOnlineViewModel endereco, 
                                                       PaySDKEnderecoCartaoOnlineViewModel enderecoEntrega)
        {
            Nome            = nome;
            Status          = status;
            Email           = email;
            DataNascimento  = dataNascimento;
            NumeroDocumento = numeroDocumento;
            TipoDocumento   = tipoDocumento;
            Endereco        = endereco;
            EnderecoEntrega = enderecoEntrega;
        }

        public override void ExecutaValidacoes()
        {
            return;
        }
    }
}