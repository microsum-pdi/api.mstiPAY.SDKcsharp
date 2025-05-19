namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.PIX
{
    public class PaySDK_PIXImediatoRespostaTransacaoVM
    {
        public CalendarioResposta Calendario { get; set; }

        public string Txid { get; set; }
        
        public int Revisao { get; set; }
        
        public Devedor Devedor { get; set; }
        
        public Loc Loc { get; set; }
        
        public string Location { get; set; }
        
        public string Status { get; set; }
        
        public Valor Valor { get; set; }
        
        public string Chave { get; set; }
        
        public string SolicitacaoPagador { get; set; }
        
        public InfoAdicionai[] InfoAdicionais { get; set; }
    }

    public class CalendarioResposta
    {
        public string Criacao { get; set; }
        
        public int Expiracao { get; set; }
    }

    public class LocResposta
    {
        public int Id { get; set; }
        
        public string Location { get; set; }
        
        public string TipoCob { get; set; }
        
        public string Criacao { get; set; }
    }
}