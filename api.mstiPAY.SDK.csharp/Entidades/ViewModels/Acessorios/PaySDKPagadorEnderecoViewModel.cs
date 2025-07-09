using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Resources;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagadorEnderecoViewModel : PaySDKNotificavel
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
            if (string.IsNullOrEmpty(Logradouro))
                AddNotification("Pagador.Endereço.Logradouro: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoLogradouro);

            if (string.IsNullOrEmpty(Numero) && string.IsNullOrEmpty(Complemento))
                AddNotification("Pagador.Endereço.Numero/Complemento: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoNumeroOuComplemento);

            if (string.IsNullOrEmpty(Bairro))
                AddNotification("Pagador.Endereço.Bairro: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoBairro);

            if (string.IsNullOrEmpty(CidadeCodigo))
                AddNotification("Pagador.Endereço.CidadeCodigo: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoCidadeCodigo);

            if (string.IsNullOrEmpty(CidadeDescricao))
                AddNotification("Pagador.Endereço.CidadeDescricao: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoCidadeDescricao);

            if (string.IsNullOrEmpty(UFDescricao))
                AddNotification("Pagador.Endereço.UFDescricao: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoUFDescricao);

            if (string.IsNullOrEmpty(CEP))
                AddNotification("Pagador.Endereç: " + PaySDKDicionario.LinkDePagamentoPagadorEnderecoCEP);
        }

        public string Logradouro { get; set; }
        
        public string Numero { get; set; }
        
        public string Complemento { get; set; }
        
        public string Bairro { get; set; }
        
        public string CidadeCodigo { get; set; }
        
        public string CidadeDescricao { get; set; }
        
        public string UFDescricao { get; set; }
        
        public string CEP { get; set; }
    }
}