using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRecebedorEnderecoViewModel : PaySDKEndereco
    {
        public PaySDKRecebedorEnderecoViewModel() { }

        public PaySDKRecebedorEnderecoViewModel(
            string logradouro, string numero, string complemento,
            string bairro, string cidadeCodigo, string cidadeDescricao,
            string uFDescricao, string ufCodigo, string cEP)
        {
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            CidadeCodigo = cidadeCodigo;
            CidadeDescricao = cidadeDescricao;
            UFDescricao = uFDescricao;
            UFCodigo = ufCodigo;
            CEP = cEP;

            ExecutaValidacoes();
        }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            string recebedor = "recebedor";
            if (string.IsNullOrEmpty(Logradouro))
                AddNotification("Recebedor.Endereço.Logradouro: " + PaySDKDicionario.LinkDePagamentoEnderecoLogradouro(recebedor));

            if (string.IsNullOrEmpty(Numero) && string.IsNullOrEmpty(Complemento))
                AddNotification("Recebedor.Endereço.Numero/Complemento: " + PaySDKDicionario.LinkDePagamentoEnderecoNumeroOuComplemento(recebedor));

            if (string.IsNullOrEmpty(Bairro))
                AddNotification("Recebedor.Endereço.Bairro: " + PaySDKDicionario.LinkDePagamentoEnderecoBairro(recebedor));

            if (string.IsNullOrEmpty(CidadeCodigo))
                AddNotification("Recebedor.Endereço.CidadeCodigo: " + PaySDKDicionario.LinkDePagamentoEnderecoCidadeCodigo(recebedor));

            if (string.IsNullOrEmpty(CidadeDescricao))
                AddNotification("Recebedor.Endereço.CidadeDescricao: " + PaySDKDicionario.LinkDePagamentoEnderecoCidadeDescricao(recebedor));

            if (string.IsNullOrEmpty(UFDescricao))
                AddNotification("Recebedor.Endereço.UFDescricao: " + PaySDKDicionario.LinkDePagamentoEnderecoUFDescricao(recebedor));

            if (string.IsNullOrEmpty(CEP))
                AddNotification("Recebedor.Endereço.CEP: " + PaySDKDicionario.LinkDePagamentoEnderecoCEP(recebedor));
        }
    }
}