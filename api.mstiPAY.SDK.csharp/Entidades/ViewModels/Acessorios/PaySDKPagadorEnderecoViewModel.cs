namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKPagadorEnderecoViewModel
    {
        public PaySDKPagadorEnderecoViewModel() { }

        public PaySDKPagadorEnderecoViewModel(string logradouro, string numero, string complemento, string bairro, string cidadeCodigo, string cidadeDescricao, string uFDescricao, string cEP)
        {
            Logradouro      = logradouro;
            Numero          = numero;
            Complemento     = complemento;
            Bairro          = bairro;
            CidadeCodigo    = cidadeCodigo;
            CidadeDescricao = cidadeDescricao;
            UFDescricao     = uFDescricao;
            CEP             = cEP;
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