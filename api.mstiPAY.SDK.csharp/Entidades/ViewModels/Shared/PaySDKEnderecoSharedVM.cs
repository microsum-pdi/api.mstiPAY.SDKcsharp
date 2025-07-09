using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKEnderecoSharedVM
    {
        /// <summary>
        /// Tipo do endereço
        /// </summary>        
        [JsonProperty(Order = 1)]
        public string TipoEndereco { get; set; }

        /// <summary>
        /// Logradouro (Avenida, Rua, Viela, etc...)
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Logradouro { get; set; }

        /// <summary>
        /// Número
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Numero { get; set; }

        /// <summary>
        /// Nome do Bairro
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Bairro { get; set; }

        /// <summary>
        /// Complemento
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Complemento { get; set; }

        /// <summary>
        /// Cep do Endereço
        /// </summary>
        [JsonProperty(Order = 6)]
        public string Cep { get; set; }

        /// <summary>
        /// Código da Cidade
        /// </summary>
        [JsonProperty(Order = 7)]
        public string CidadeCodigo { get; set; }

        /// <summary>
        /// Descrição/Nome da Cidade
        /// </summary>
        [JsonProperty(Order = 8)]
        public string CidadeDescricao { get; set; }

        /// <summary>
        /// Descrição/Nome da UF
        /// </summary>
        [JsonProperty(Order = 9)]
        public string UFDescricao { get; set; }

        /// <summary>
        /// Código da UF
        /// </summary>
        [JsonProperty(Order = 10)]
        public string UFCodigo { get; set; }

        /// <summary>
        /// Sigla da UF
        /// </summary>
        [JsonProperty(Order = 11)]
        public string UFSigla { get; set; }

        /// <summary>
        /// Código do País
        /// </summary>
        [JsonProperty(Order = 12)]
        public string PaisCodigo { get; set; }

        /// <summary>
        /// Descrição/Nome do País
        /// </summary>
        [JsonProperty(Order = 13)]
        public string PaisDescricao { get; set; }
    }
}
