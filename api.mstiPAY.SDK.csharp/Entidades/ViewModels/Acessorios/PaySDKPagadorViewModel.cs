namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKDadosPagadorViewModel
    {
        public PaySDKDadosPagadorViewModel() { }
        
        public PaySDKDadosPagadorViewModel(string nome, string cPFCNPJ, string telefone, string email, PaySDKPagadorEnderecoViewModel endereco)
        {
            Nome = nome;
            CPFCNPJ = cPFCNPJ;
            Telefone = telefone;
            Email = email;
            Endereco = endereco;
        }

        public string Nome { get; set; }
        public string CPFCNPJ { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public PaySDKPagadorEnderecoViewModel Endereco { get; set; }
    }
}