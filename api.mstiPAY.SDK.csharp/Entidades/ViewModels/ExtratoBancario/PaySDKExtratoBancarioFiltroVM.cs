using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKExtratoBancarioFiltroVM
    {
        /// <summary>
        /// Filtro por ambiente
        /// </summary>
        [JsonProperty(Order = 1)]
        [JsonSchemaExtensionData("example", EPaySDKTipoAmbiente.Homologação)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Filtro por banco da transação
        /// </summary>
        [JsonProperty(Order = 2)]
        [JsonSchemaExtensionData("example", EPaySDKBancoIntegrador.BancoBrasil)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Filtro por data inicial. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 3)]
        [JsonSchemaExtensionData("example","2025-08-01")]
        public string DataInicial { get; set; }

        /// <summary>
        /// Filtro por data final. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 4)]
        [JsonSchemaExtensionData("example", "2025-08-05")]
        public string DataFinal { get; set; }
    }
}
