using api.mstiPAY.SDKcsharp.Entidades.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoOnline
{
    public class PaySDKOperacaoCartaoPinpadRequisicaoViewModel
    {
        /// <summary> 
        /// Ambiente:
        /// 
        /// <para>1 - Produção</para> 
        /// <para>2 - SandBox(Homologação)</para> 
        /// 
        /// </summary> 
        public string Ambiente { get; set; }

        /// <summary>
        /// SISTEMA a ser utilizada: Cielo, Elgin, PayGo
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaySDKFinanceira SISTEMA { get; set; }

        /// <summary>
        /// Tipo de operação
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaySDKCartaoTipoOperacao Tipo { get; set; }

        /// <summary>
        /// Operação A vista 
        /// </summary>
        public bool Avista { get; set; } = true;

        /// <summary>
        /// Número do Terminal
        /// </summary>
        public string Terminal { get; set; }
    }
}