using api.mstiPAY.SDKcsharp.Entidades.Enums;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Gateway
{
    public class PaySDKGatewayRequisicaoViewModel
    {
        /// <summary> 
        /// Gateway:
        /// 
        /// <para>1 - PagSeguro</para> 
        /// <para>2 - PayPal</para> 
        /// 
        /// </summary> 
        public EPaySDKServicoGateway Gateway { get; set; }

        /// <summary>
        /// Valor do pagamento:
        /// </summary>
        public double Valor { get; set; }

        /// <summary>
        /// Usuário no gateway:
        /// </summary>
        public string Usuario { get; set; }

        /// <summary>
        /// Senha no gateway:
        /// </summary>
        public string Senha { get; set; }
    }
}