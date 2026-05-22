using api.mstiPAY.SDK.csharp.Entidades.Enums;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoPagamento
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoPagamentoFiltroVM
    {
        /// <summary>
        /// Filtro por ambiente
        /// </summary>
        [JsonProperty(Order = 1)]
        [JsonSchemaExtensionData("example", EPaySDKTipoAmbiente.Homologação)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Filtro por banco
        /// </summary>
        [JsonProperty(Order = 2)]
        [JsonSchemaExtensionData("example", EPaySDKBancoIntegrador.BancoBrasil)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Data vencimento inicial (formato: "yyyy-MM-dd", default: DateTime.Now).
        /// </summary>
        [JsonProperty(Order = 3)]
        [JsonSchemaExtensionData("example", "2025-08-01")]
        public string DataVencimentoInicial { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        /// <summary>
        /// Data vencimento final (formato: "yyyy-MM-dd", default: DateTime.Now).
        /// </summary>
        [JsonProperty(Order = 4)]
        [JsonSchemaExtensionData("example", "2025-08-05")]
        public string DataVencimentoFinal { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
    }
}
