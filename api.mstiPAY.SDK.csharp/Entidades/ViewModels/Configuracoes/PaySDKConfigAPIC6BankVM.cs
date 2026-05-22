using MongoDB.Bson.Serialization.Attributes;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPIC6BankVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public PaySDKConfigAPIC6BankAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public PaySDKConfigAPIC6BankAmbienteVM Producao { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPIC6BankAmbienteVM
    {
        /// <summary>
        /// Credencial (ClientId) para acionar as APIs do C6Bank
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Credencial secreta (ClientSecret) para acionar as APIs do C6Bank
        /// </summary>
        public string ClientSecret { get; set; }
    }
}
