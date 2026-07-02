using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Resources;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagadorEnderecoViewModel : PaySDKEndereco
    {
        public PaySDKPagadorEnderecoViewModel() { }

        public PaySDKPagadorEnderecoViewModel(string logradouro, string numero, string complemento, string bairro, string cidadeCodigo, string cidadeDescricao, string uFDescricao, string cEP)
        {
            Logradouro = logradouro;
            Numero = numero;
            Complemento = complemento;
            Bairro = bairro;
            CidadeCodigo = cidadeCodigo;
            CidadeDescricao = cidadeDescricao;
            UFDescricao = uFDescricao;
            CEP = cEP;

            ExecutaValidacoes();
        }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            string pagador = "pagador";
            if (string.IsNullOrEmpty(Logradouro))
                AddNotification("Pagador.Endereço.Logradouro: " + PaySDKDicionario.LinkDePagamentoEnderecoLogradouro(pagador));

            if (string.IsNullOrEmpty(Numero) && string.IsNullOrEmpty(Complemento))
                AddNotification("Pagador.Endereço.Numero/Complemento: " + PaySDKDicionario.LinkDePagamentoEnderecoNumeroOuComplemento(pagador));

            if (string.IsNullOrEmpty(Bairro))
                AddNotification("Pagador.Endereço.Bairro: " + PaySDKDicionario.LinkDePagamentoEnderecoBairro(pagador));

            if (string.IsNullOrEmpty(CidadeCodigo))
                AddNotification("Pagador.Endereço.CidadeCodigo: " + PaySDKDicionario.LinkDePagamentoEnderecoCidadeCodigo(pagador));

            if (string.IsNullOrEmpty(CidadeDescricao))
                AddNotification("Pagador.Endereço.CidadeDescricao: " + PaySDKDicionario.LinkDePagamentoEnderecoCidadeDescricao(pagador));

            if (string.IsNullOrEmpty(UFDescricao))
                AddNotification("Pagador.Endereço.UFDescricao: " + PaySDKDicionario.LinkDePagamentoEnderecoUFDescricao(pagador));

            if (string.IsNullOrEmpty(CEP))
                AddNotification("Pagador.Endereço.CEP: " + PaySDKDicionario.LinkDePagamentoEnderecoCEP(pagador));
        }
    }
}