using System;

namespace api.mstiEFD.SDK.csharp.Extensions
{
    public static class PaySDKExceptionExtensions
    {
        /// <summary>
        /// Obtém todas as messagens de erro das InnerException encadeadas
        /// </summary>
        /// <returns>retorna a ultima mensagem</returns>
        public static string PayGetAllInnerExceptionMessages(this Exception ex)
        {
            if (ex == null) { return ""; }
            if (ex?.InnerException == null)
            {
                return ex?.Message;
            }
            else
            {
                return ex?.Message + "\n" + PayGetAllInnerExceptionMessages(ex?.InnerException);
            }
        }
    }
}