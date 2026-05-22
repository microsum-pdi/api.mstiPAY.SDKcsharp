using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF
{
    public class PaySDKFiltroTEFVM
    {
        /// <summary>
        /// Filtro por ambiente
        /// </summary>
        [JsonProperty(Order = 1)]
        [JsonSchemaExtensionData("example", EPaySDKTipoAmbiente.Homologação)]
        public EPaySDKTipoAmbiente? Ambiente { get; set; }

        /// <summary>
        /// Filtro por tipo da operação
        /// </summary>
        [JsonProperty(Order = 2)]
        [JsonSchemaExtensionData("example", EPaySDKTEFTipoOperacao.Debito)]
        public EPaySDKTEFTipoOperacao TipoOperacao { get; set; }

        /// <summary>
        /// Filtro por situação
        /// </summary>
        [JsonProperty(Order = 3)]
        [JsonSchemaExtensionData("example", EPaySDKSituacaoTransacaoTEF.Autorizada)]
        public EPaySDKSituacaoTransacaoTEF Situacao { get; set; }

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
