using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Acessorios
{
    public class PaySDKSessaoAdministrativaViewModel
    {
        /// <summary>
        /// Token de acesso do cliente
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Data de expiração da sessão administrativa
        /// </summary>
        public DateTime ExpiracaoDaSessao { get; set; }
    }
}
