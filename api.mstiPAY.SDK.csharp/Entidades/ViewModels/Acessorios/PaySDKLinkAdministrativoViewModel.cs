using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Acessorios
{
    public class PaySDKLinkAdministrativoViewModel
    {
        /// <summary>
        /// Data de expiração da sessão administrativa, após essa data será necessário solicitar um novo link administrativo
        /// </summary>
        public DateTime ExpiracaoDaSessao { get; set; }

        /// <summary>
        /// Link do checkout administrativo do cliente
        /// </summary>
        public string UrlCheckoutAdministrativo { get; set; }
    }
}
