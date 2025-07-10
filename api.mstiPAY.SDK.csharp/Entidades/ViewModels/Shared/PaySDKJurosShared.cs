using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKJurosShared
    {
        /// <summary> 
        /// Código utilizado para identificar o tipo de taxa de juros.
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS BOLETO:***</para>
        /// 
        /// <para>Bradesco / Sicredi: </para>
        /// <para>1 - Valor</para>
        /// <para>2 - Percentual</para>
        /// 
        /// <para>Banco do Brasil / Sicoob: </para> 
        /// <para>0 - Dispensar</para> 
        /// <para>1 - Valor Dia Atraso</para> 
        /// <para>2 - Taxa Mensal</para> 
        /// <para>3 - Isento</para> 
        /// 
        /// Se informado ‘0’ (zero) ou ‘3’ (três), os campos “PERCENTUAL DE JUROS DO TÍTULO” e “VALOR DO JUROS DO TÍTULO” não devem ser informados ou ser informados igual a ‘0’ (zero). 
        /// O valor de juros e multa incidem sobre o valor atual do boleto(valor do boleto - valor de abatimento). 
        /// Tipo de taxa de juros.
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS PIX:***</para>
        /// 
        /// <para>1 - Valor (dias corridos)</para>
        /// <para>2 - Percentual ao dia (dias corridos)</para>
        /// <para>3 - Percentual ao mês (dias corridos)</para>
        /// <para>4 - Percentual ao ano (dias corridos)</para>
        /// <para>5 - Valor (dias úteis)</para>
        /// <para>6 - Percentual ao dia (dias úteis)</para>
        /// <para>7 - Percentual ao mês (dias úteis)</para>
        /// <para>8 - Percentual ao ano (dias úteis)</para>
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }

        /// <summary>
        /// Data a partir da qual será calculado juros, no formato "yyyy-MM-dd"
        /// <para>Bradesco: Não pode ter um intervalo maior que 100 dias após a Data de Vencimento</para>
        /// <para>Sicoob: Deve ser maior que a data de vencimento do boleto e menor ou igual que data limite de pagamento</para>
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
        /// Definir uma porcentagem de juros >= 000 (dois últimos caracteres representam as casas decimais)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Definir um valor de juros >= 000 (dois últimos caracteres representam os centavos)
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Valor { get; set; }
    }
}
