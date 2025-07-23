using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.Enums
{
    /// <summary>
    /// Situação da Transação PIX:
    /// 
    /// <para>1 - Ativa</para>
    /// <para>2 - Concluida</para>
    /// <para>3 - CanceladaRecebedor</para>
    /// <para>4 - CanceladaPagador</para>
    /// 
    /// </summary>
    [ComVisible(true)]
    public enum EPaySDKSituacaoTransacaoPIX
    {
        /// <summary>
        /// 1 - Ativa
        /// </summary>
        Ativa = 1,

        /// <summary>
        /// 2 - Concluida
        /// </summary>
        Concluida = 2,

        /// <summary>
        /// 3 - Cancelada pelo Recebedor
        /// </summary>
        CanceladaRecebedor = 3,

        /// <summary>
        /// 4 - Cancelada pelo Pagador
        /// </summary>
        CanceladaPagador = 4
    }
}
