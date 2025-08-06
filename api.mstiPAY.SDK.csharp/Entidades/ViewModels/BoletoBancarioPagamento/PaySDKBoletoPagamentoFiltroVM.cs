using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancarioPagamento
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoPagamentoFiltroVM
    {
        [JsonProperty(Order = 1)]
        [JsonSchemaExtensionData("example", EPaySDKTipoAmbiente.Homologação)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        [JsonProperty(Order = 2)]
        [JsonSchemaExtensionData("example", EPaySDKBancoExtrato.BancoBrasil)]
        public EPaySDKBancoIntegrador BancoExtrato { get; set; }

        /// <summary>
        /// Data inicial (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 3)]
        [JsonSchemaExtensionData("example", "2025-08-01")]
        public string DataVencimentoInicial { get; set; }

        /// <summary>
        /// Data final (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 4)]
        [JsonSchemaExtensionData("example", "2025-08-05")]
        public string DataVencimentoFinal { get; set; }
    }
}
