namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKFaturaViewModel
    {
        /// <summary> 
        /// Atributo identificador da fatura 
        /// </summary> 
        public string? IdFatura { get; set; }

        /// <summary>
        /// Descrição da fatura. Texto livre informativo para o pagador
        /// </summary>
        public string? Descricao { get; set; }

        /// <summary> 
        /// Data de vencimento da fatura (formato "yyyy-MM-dd") 
        /// </summary> 
        public string? Vencimento { get; set; }

        /// <summary> 
        /// Valor da fatura (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15750" => "R$ 157,50"</para> 
        /// <para>Ex.: "19900" => "R$ 199,00"</para> 
        /// </summary> 
        public int Valor { get; set; }
    }
}