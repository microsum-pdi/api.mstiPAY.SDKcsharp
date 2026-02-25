using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.Enums
{
    /// <summary> 
    /// Tipo de integradora que será utilizada para o pagamento:
    /// 
    /// </summary> 
    [ComVisible(true)]
    public enum EPaySDKTipoIntegrador
    {
        #region CARTÃO

        /// <summary>
        /// Transação processada pela "API Cielo eCommerce"
        /// <para>https://developercielo.github.io/manual/cielo-ecommerce</para>
        /// </summary>
        [JsonProperty(PropertyName = "Cielo_API_eCommerce", Required = Required.Always)]
        Cielo_API_eCommerce,

        /// <summary>
        /// Transação processada pela "Rede"
        /// <para>https://www.userede.com.br/desenvolvedores/pt/home</para>
        /// </summary>
        [JsonProperty(PropertyName = "Redecard_eRede", Required = Required.Always)]
        Redecard_eRede,

        #endregion

        #region BOLETO

        /// <summary>
        /// Recebimento via boleto, utilizando a API do Banco do Brasil
        /// <para>https://apoio.developers.bb.com.br/referency/post/5f4f8342b71fb5001268c9ac</para>
        /// </summary>
        [JsonProperty(PropertyName = "BancoBrasil_Cobranca")]
        BancoBrasil_Cobranca,

        /// <summary>
        /// Recebimento via boleto, utilizando a API do Bradesco
        /// <para>https://developers.bradesco.com.br/#</para>
        /// </summary>
        [JsonProperty(PropertyName = "Bradesco_Cobranca")]
        Bradesco_Cobranca,

        /// <summary>
        /// Recebimento via boleto, utilizando a API do Sicoob
        /// <para>https://developers.sicoob.com.br/portal/documentacao</para>
        /// </summary>
        [JsonProperty(PropertyName = "Sicoob_Cobranca")]
        Sicoob_Cobranca,

        /// <summary>
        /// Recebimento via boleto, utilizando a API do Sicredi
        /// <para>https://developer.sicredi.com.br/api-portal/pt-br</para>
        /// </summary>
        [JsonProperty(PropertyName = "Sicredi_Cobranca")]
        Sicredi_Cobranca,

        /// <summary>
        /// Recebimento via boleto, utilizando a API do Santander
        /// <para>https://developer.santander.com.br/api/user-guide/emissao-de-boletos-visao-geral</para>
        /// </summary>
        [JsonProperty(PropertyName = "Santander_Cobranca")]
        Santander_Cobranca,

        #endregion

        #region Pix

        /// <summary>
        /// Recebimento via PIX, utilizando a API do Banco do Brasil
        /// <para>https://apoio.developers.bb.com.br/referency/post/684b0a69931b8e0012407d34</para>
        /// </summary>
        [JsonProperty(PropertyName = "BancoBrasil_PIX")]
        BancoBrasil_PIX,

        /// <summary>
        /// Recebimento via PIX, utilizando a API do Bradesco
        /// <para>https://developers.bradesco.com.br/#</para>
        /// </summary>
        [JsonProperty(PropertyName = "Bradesco_PIX")]
        Bradesco_PIX,

        /// <summary>
        /// Recebimento via PIX, utilizando a API do Sicoob
        /// <para>https://developers.sicoob.com.br/portal/documentacao</para>
        /// </summary>
        [JsonProperty(PropertyName = "Sicoob_PIX")]
        Sicoob_PIX,

        #endregion

        #region TEF

        /// <summary>
        /// Recebimento via TEF, utilizando a aplicação ELGIN TEF HUB
        /// <para>https://elgindevelopercommunity.github.io/group__g14.html</para>
        /// </summary>
        [JsonProperty(PropertyName = "Elgin_Tef_Hub")]
        Elgin_Tef_Hub,

        #endregion
    }
}