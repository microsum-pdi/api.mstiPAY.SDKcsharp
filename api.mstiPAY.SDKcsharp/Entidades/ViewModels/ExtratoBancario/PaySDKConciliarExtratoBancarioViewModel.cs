using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario
{
    public class PaySDKConciliarExtratoBancarioViewModel
    {
        /// <summary> 
        /// Banco do boleto:
        /// 
        /// <para>1 - Bradesco</para> 
        /// <para>2 - BancoBrasil</para> 
        /// 
        /// </summary> 
        public EPaySDKBancoExtrato Banco { get; set; }

        /// <summary>
        /// Valor do boleto:
        /// </summary>
        public double Valor { get; set; }

        /// <summary>
        /// Quantidade de parcelas:
        /// </summary>
        public double Parcelas { get; set; }
    }
}