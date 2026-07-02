using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Base
{
    public class PaySDKPessoa: PaySDKNotificavel
    {
        /// <summary>
        /// Nome do pagador/recebedor
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// CPF ou CNPJ do pagador/recebedor
        /// </summary>
        public string CPFCNPJ { get; set; }

        /// <summary>
        /// Telefone do pagador/recebedor
        /// </summary>
        public string Telefone { get; set; }

        /// <summary>
        /// Email do pagador/recebedor
        /// </summary>
        public string Email { get; set; }

        public override void ExecutaValidacoes()
        {
            throw new System.NotImplementedException();
        }
    }
}
