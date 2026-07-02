using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDadosRecebedorViewModel : PaySDKPessoa
    {
        public PaySDKDadosRecebedorViewModel() { }
        
        public PaySDKDadosRecebedorViewModel(string nome, string cPFCNPJ, string telefone, string email, PaySDKRecebedorEnderecoViewModel endereco)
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
            string recebedor = "recebedor";

            if (string.IsNullOrEmpty(Nome))
                AddNotification("Recebedor.Nome: " + PaySDKDicionario.LinkDePagamentoNome(recebedor));

            if (string.IsNullOrEmpty(CPFCNPJ))
                AddNotification("Recebedor.CPF_CNPJ: " + PaySDKDicionario.LinkDePagamentoCPF_CNPJ(recebedor));

            if (string.IsNullOrEmpty(Telefone))
                AddNotification("Recebedor.Telefone: " + PaySDKDicionario.LinkDePagamentoTelefone(recebedor));

            if (string.IsNullOrEmpty(Email))
                AddNotification("Recebedor.Email: " + PaySDKDicionario.LinkDePagamentoEmail(recebedor));

            if (Endereco == null)
                AddNotification("Recebedor.Endereço: " + PaySDKDicionario.LinkDePagamentoEndereco(recebedor));
            else
                AddNotifications(Endereco.Notifications);
        }

        /// <summary>
        /// Dados de endereço do recebedor
        /// </summary>
        public PaySDKRecebedorEnderecoViewModel Endereco { get; set; }
    }
}