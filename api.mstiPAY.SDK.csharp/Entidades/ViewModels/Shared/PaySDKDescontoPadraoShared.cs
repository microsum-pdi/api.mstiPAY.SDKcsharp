using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDescontoPadraoShared : PaySDKDescontoBaseShared
    {
        /// <summary> 
        /// Como o desconto será concedido.
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS BOLETO:***</para>
        /// 
        /// <para>Santander:</para>
        /// <para>0 - Isento</para>
        /// <para>1 - Vlr Fixo até a Data Informada</para>
        /// <para>2 - Vlr por Antecipação Dia Corrido</para>
        /// <para>3 - Vlr por Antecipação Dia Útil</para>
        /// 
        /// <para>Sicoob:</para>
        /// <para>0 - Sem Desconto</para> 
        /// <para>1 - Vlr Fixo até a Data Informada</para> 
        /// <para>2 - Percentual até a Data Informada</para> 
        /// <para>3 - Vlr por Antecipação Dia Corrido</para> 
        /// <para>4 - Vlr por Antecipação Dia Útil</para> 
        /// <para>5 - Percentual por Antecipação Dia Corrido</para> 
        /// <para>6 - Percentual por Antecipação Dia Útil</para>
        /// 
        /// <para>Bradesco / Sicredi:</para>
        /// <para>1 - Valor</para>
        /// <para>2 - Percentual</para>
        /// 
        /// <para>Banco do Brasil:</para>
        /// <para>0 - Sem Desconto</para> 
        /// <para>1 - Vlr Fixo Ate a Data Informada</para> 
        /// <para>2 - Percentual Ate a Data Informada</para> 
        /// <para>3 - Desconto por Dia de Antecipacao</para> 
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// 
        /// <para>***DOMÍNIOS PIX:***</para>
        /// 
        /// <para>1 - Valor Fixo até a[s] data[s] informada[s]</para>
        /// <para>2 - Percentual até a data informada</para>
        /// <para>3 - Valor por antecipação dia corrido</para>
        /// <para>4 - Valor por antecipação dia útil</para>
        /// <para>5 - Percentual por antecipação dia corrido</para>
        /// <para>6 - Percentual por antecipação dia útil</para>
        /// 
        /// <para></para>
        /// -----------------------------------------------------------------
        /// <para></para>
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDescontoBaseShared
    {
        /// <summary>
        /// Definir uma data de expiração do desconto, no formato "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 1)]
        public string DataExpiracao { get; set; }

        /// <summary>
        /// Definir uma porcentagem de desconto >= 000 (dois últimos caracteres representam as casas decimais).
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Definir um valor de desconto >= 000, (dois últimos caracteres simbolizam os centavos).
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Valor { get; set; }
    }
}
