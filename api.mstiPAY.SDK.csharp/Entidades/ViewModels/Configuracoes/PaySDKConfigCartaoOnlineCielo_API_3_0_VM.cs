using MongoDB.Bson.Serialization.Attributes;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    /// <summary>
    /// **Configurações para integração com a API Cielo Ecommerce 3.0**
    ///  | Documentação da API API Cielo Ecommerce 3.0                               |
    ///  | ------------------------------------------------------------------------- |
    ///  <para></para>
    ///  | [Documentação](https://developercielo.github.io/manual/cielo-ecommerce).  |
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]    
    public class PaySDKConfigCartaoOnlineCielo_API_3_0_VM
    {
        /// <summary> 
        /// Identificador da loja na Cielo 
        /// </summary> 
        public string MerchantId { get; set; }

        /// <summary> 
        /// Chave Publica para Autenticação Dupla na Cielo 
        /// </summary> 
        public string MerchantKey { get; set; }

        [ComVisible(false)]
        public bool IsValid()
        {
            return !string.IsNullOrEmpty(MerchantKey) && !string.IsNullOrEmpty(MerchantId);
        }
    }
}