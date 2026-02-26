using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    public class PaySDKFiltroTEFVM
    {
        [JsonProperty(Order = 1)]
        [JsonSchemaExtensionData("example", EPaySDKTipoAmbiente.Homologação)]
        public EPaySDKTipoAmbiente? Ambiente { get; set; }

        [JsonProperty(Order = 2)]
        [JsonSchemaExtensionData("example", EPaySDKTEFTipoOperacao.Debito)]
        public EPaySDKTEFTipoOperacao TipoOperacao { get; set; }

        [JsonProperty(Order = 3)]
        [JsonSchemaExtensionData("example", EPaySDKSituacaoTransacaoTEF.Autorizada)]
        public EPaySDKSituacaoTransacaoTEF Situacao { get; set; }

        /// <summary>
        /// Data inicial (formato: "yyyy-MM-dd", default: DateTime.Now).
        /// </summary>
        [JsonProperty(Order = 4)]
        [JsonSchemaExtensionData("example", "2025-08-01")]
        public string DataInicial { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        /// <summary>
        /// Data vencimento final (formato: "yyyy-MM-dd", default: DateTime.Now).
        /// </summary>
        [JsonProperty(Order = 5)]
        [JsonSchemaExtensionData("example", "2025-08-05")]
        public string DataFinal { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

        /// <summary>
        /// Define o limite de registros retornados por requisição. (default: 100)
        /// </summary>
        [JsonProperty(Order = 5)]
        [JsonSchemaExtensionData("example", 100)]
        public int Limit { get; set; } = 100;

        /// <summary>
        /// Define quantos registros ignorar para que então o limite seja aplicado. (default: 0).
        /// </summary>
        [JsonProperty(Order = 5)]
        [JsonSchemaExtensionData("example", 0)]
        public int Skip { get; set; } = 0;
    }
}
