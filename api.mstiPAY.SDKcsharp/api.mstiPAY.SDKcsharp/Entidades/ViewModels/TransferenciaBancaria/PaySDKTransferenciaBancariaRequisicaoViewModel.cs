using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TransferenciaBancaria
{
    public class PaySDKTransferenciaBancariaRequisicaoViewModel
    {
        /// <summary> 
        /// Banco da transferência:
        /// 
        /// <para>1 - Bradesco</para> 
        /// <para>2 - Banco do Brasil</para> 
        /// 
        /// </summary> 
        public EPaySDKBancoTransferencia Banco { get; set; }

        /// <summary>
        /// Valor do pagamento:
        /// </summary>
        public double Valor { get; set; }
    }
}