using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDadosPagadorViewModel : PaySDKPessoa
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
            string pagador = "pagador";

            if (string.IsNullOrEmpty(Nome))
                AddNotification("Pagador.Nome: " + PaySDKDicionario.LinkDePagamentoNome(pagador));

            if (string.IsNullOrEmpty(CPFCNPJ))
                AddNotification("Pagador.CPF_CNPJ: " + PaySDKDicionario.LinkDePagamentoCPF_CNPJ(pagador));

            if (string.IsNullOrEmpty(Telefone))
                AddNotification("Pagador.Telefone: " + PaySDKDicionario.LinkDePagamentoTelefone(pagador));

            if (string.IsNullOrEmpty(Email))
                AddNotification("Pagador.Email: " + PaySDKDicionario.LinkDePagamentoEmail(pagador));

            if (Endereco == null)
                AddNotification("Pagador.Endereço: " + PaySDKDicionario.LinkDePagamentoEndereco(pagador));
            else
                AddNotifications(Endereco.Notifications);
        }

        /// <summary>
        /// Dados de endereço do pagador
        /// </summary>
        public PaySDKPagadorEnderecoViewModel Endereco { get; set; }
    }
}