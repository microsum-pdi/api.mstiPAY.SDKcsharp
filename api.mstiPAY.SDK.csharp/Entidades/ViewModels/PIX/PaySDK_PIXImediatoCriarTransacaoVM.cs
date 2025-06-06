namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.PIX
{
    public class PaySDK_PIXImediatoCriarTransacaoVM
    {
        
        public Calendario Calendario { get; set; }
        
        public Devedor Devedor { get; set; }
        
        public Loc Loc { get; set; }
        
        public Valor Valor { get; set; }
        
        public string Chave { get; set; }
        
        public string SolicitacaoPagador { get; set; }
        
        public InfoAdicionai[] InfoAdicionais { get; set; }
    }

    public class Calendario
    {
        public int Expiracao { get; set; }
    }

    public class Devedor
    {
        public string Cpf { get; set; }
        
        public string Cnpj { get; set; }
        
        public string Nome { get; set; }
    }

    public class InfoAdicionai
    {
        public string Nome { get; set; }
        
        public string Valor { get; set; }
    }

    public class Loc
    {
        public int Id { get; set; }
    }

    public class Retirada
    {
        public Saque Saque { get; set; }
        
        public Troco Troco { get; set; }
    }

    public class Root
    {
        public Calendario Calendario { get; set; }
        
        public Devedor Devedor { get; set; }
        
        public Loc Loc { get; set; }
        
        public Valor Valor { get; set; }
        
        public string Chave { get; set; }
        
        public string SolicitacaoPagador { get; set; }
        
        public InfoAdicionai[] InfoAdicionais { get; set; }
    }

    public class Saque
    {
        public string Valor { get; set; }
        
        public int ModalidadeAlteracao { get; set; }
        
        public string ModalidadeAgente { get; set; }
        
        public string PrestadorDoServicoDeSaque { get; set; }
    }

    public class Troco
    {
        public string Valor { get; set; }
        public int ModalidadeAlteracao { get; set; }
        public string ModalidadeAgente { get; set; }
        public string PrestadorDoServicoDeSaque { get; set; }
    }

    public class Valor
    {
        public string Original { get; set; }
        
        public int ModalidadeAlteracao { get; set; }
        
        public Retirada Retirada { get; set; }
    }
}