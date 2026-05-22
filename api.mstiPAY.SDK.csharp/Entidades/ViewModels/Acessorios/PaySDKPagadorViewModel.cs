using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDadosPagadorViewModel : PaySDKNotificavel
    {
        public PaySDKDadosPagadorViewModel() { }
        
        public PaySDKDadosPagadorViewModel(string nome, string cPFCNPJ, string telefone, string email, PaySDKPagadorEnderecoViewModel endereco)
        {
            Nome = nome;
            CPFCNPJ = cPFCNPJ;
            Telefone = telefone;
            Email = email;
            Endereco = endereco;

            // Executa as validações dos filhos dessa classe
            Endereco?.ExecutaValidacoes();

            ExecutaValidacoes();
        }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            if (string.IsNullOrEmpty(Nome))
                AddNotification("Pagador.Nome: " + PaySDKDicionario.LinkDePagamentoPagadorNome);

            if (string.IsNullOrEmpty(CPFCNPJ))
                AddNotification("Pagador.CPF_CNPJ: " + PaySDKDicionario.LinkDePagamentoPagadorCPF_CNPJ);

            if (string.IsNullOrEmpty(Telefone))
                AddNotification("Pagador.Telefone: " + PaySDKDicionario.LinkDePagamentoPagadorTelefone);

            if (string.IsNullOrEmpty(Email))
                AddNotification("Pagador.Email: " + PaySDKDicionario.LinkDePagamentoPagadorEmail);

            if (Endereco == null)
                AddNotification("Pagador.Endereço: " + PaySDKDicionario.LinkDePagamentoPagadorEndereco);
            else
                AddNotifications(Endereco.Notifications);
        }

        /// <summary>
        /// Nome do pagador
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// CPF ou CNPJ do pagador
        /// </summary>
        public string CPFCNPJ { get; set; }
        
        /// <summary>
        /// Telefone do pagador
        /// </summary>
        public string Telefone { get; set; }
        
        /// <summary>
        /// Email do pagador
        /// </summary>
        public string Email { get; set; }
        
        /// <summary>
        /// Dados de endereço do pagador
        /// </summary>
        public PaySDKPagadorEnderecoViewModel Endereco { get; set; }
    }
}