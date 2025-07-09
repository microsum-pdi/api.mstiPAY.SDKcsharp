using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class DadosPagamentoInputOpcoesMultaVM
    {
        /// <summary> 
        /// Taxa percentual de multa por atraso. Será aplicada uma única vez (entre '000' e '10000')
        /// <para></para> 
        /// 
        /// Os dois últimos caracteres representam os centavos
        /// <para></para> 
        /// 
        /// <para>Exemplos:</para> 
        /// <para>"003"    => "0,03%"</para> 
        /// <para>"035"    => "0,35%"</para> 
        /// <para>"100"    => "1,00%"</para> 
        /// <para>"10000"  => "100,00%"</para> 
        /// <para></para> 
        /// 
        /// <para>- ValorMulta      = (Taxa * ValorOriginal)</para> 
        /// <para>- TotalAtualizado = (ValorOriginal + ValorMulta + ValorJuro)</para> 
        /// </summary>
        public string Porcentagem { get; set; }

        /// <summary>
        /// Dias após o vencimento, para aplicação da multa
        /// </summary>
        public string Dias { get; set; }
    }
}