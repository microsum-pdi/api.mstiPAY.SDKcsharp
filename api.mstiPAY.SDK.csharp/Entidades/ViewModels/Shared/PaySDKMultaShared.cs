using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKMultaShared
    {
        /// <summary> 
        /// Código para identificação do tipo de multa para a Cobrança, inteiro >= 0. 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS BOLETO:***</para>
        /// 
        /// <para>Bradesco / Sicredi:</para>
        /// <para>1 - Valor</para>
        /// <para>2 - Percentual</para>
        /// 
        /// <para>Banco do Brasil / Sicoob:</para>
        /// <para>0 - Sem multa</para> 
        /// <para>1 - Valor da Multa</para> 
        /// <para>2 - Percentual da Multa</para> 
        /// 
        /// Se informado ‘0’ (zero) os campos “DATA DE MULTA”, “PERCENTUAL DE MULTA” e “VALOR DA MULTA” não devem ser informados ou ser informados iguais a ‘0’ (zero). 
        /// O valor de juros e multa incidem sobre o valor atual do boleto(valor do boleto - valor de abatimento). 
        /// Como a multa será concedida, inteiro >= 0. 
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS PIX:***</para>
        /// 
        /// <para>1 - Valor</para>
        /// <para>2 - Percentual</para>
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }

        /// <summary>
        /// Se tipo > 0, Definir uma data de multa, no formato "yyyy-MM-dd"
        /// <para>No Bradesco, não pode ter um intervalo maior que 100 dias após a Data de Vencimento</para>
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>Obs.: Utilizado somente em Boletos.</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Data { get; set; }

        /// <summary>
        /// Definir uma porcentagem de multa >= 000 (dois últimos caracteres representam as casas decimais)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Definir valor da multa >= 000 (dois últimos caracteres representam as casas decimais)
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Valor { get; set; }
    }
}
