using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKPagadorSharedVM
    {
        /// <summary> 
        /// Código que identifica o tipo de inscrição do Pagador. 
        /// Domínios: 
        /// <para>1 - CPF</para>  
        /// <para>2 - CNPJ</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int TipoInscricao { get; set; }

        /// <summary>
        /// Número de inscrição do pagador. Para o tipo = 1, informar numero do CPF. Para o tipo = 2, informar numero do CNPJ.
        /// </summary>
        [JsonProperty(Order = 2)]
        public string NumeroInscricao { get; set; }

        /// <summary>
        /// Nome do pagador.
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Nome { get; set; }

        /// <summary>
        /// Número de telefone do pagador
        /// <para>No Bradesco, utilizar formato: 01234567891</para>
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Telefone { get; set; }

        /// <summary>
        /// Email do Pagador
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Email { get; set; }

        /// <summary>
        /// Dados de Endereço do Pagador
        /// </summary>
        [JsonProperty(Order = 6)]
        public PaySDKEnderecoSharedVM Endereco { get; set; }
    }
}
