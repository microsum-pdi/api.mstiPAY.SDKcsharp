using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// **Para consumir as API's do banco sicoob em ambiente de produção e obter as credenciais de acesso**
    /// <para></para>
    /// 
    /// É necessário realizar seu cadastro no portal developers do banco: 
    /// <para></para>
    /// 
    /// [Portal Developers](https://developers.sicoob.com.br/portal/cadastro)
    /// <para></para>
    /// 
    /// Após logar na sua conta, deve-se criar um aplicativo de produção, para criação desse aplicativo seguir os seguintes requisitos:
    /// <para></para>
    /// 
    /// 1. Possuir seus dados de acesso do aplicativo sicoob mobile banking.
    /// <para></para>
    /// 
    /// 2. Possuir a chave pública do certificado digital. (link com exemplo de como extrair chave pública do certificado: https://developers.sicoob.com.br/portal/documentacao?slugitem=seguranca&amp;slugsubitem=certificado-digital).
    /// <para></para>
    /// 
    /// Após a geração do aplicativo, as aplicações de acesso e as credenciais geradas estarão disponíveis no menu meus aplicativos para cada aplicativo criado.
    ///
    /// <para></para>
    /// -----------------------------------------------------------------
    /// <para></para>
    ///  
    /// Link com manual em vídeo completo disponibilizado pela equipe sicoob com passo a passo para criação de aplicativo de produção:
    /// <para></para>
    /// 
    /// [Manual em vídeo](https://developers.sicoob.com.br/portal/documentacao?slugitem=apis-do-sicoob&amp;slugsubitem=aplicativos-de-producao)
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPISicoobVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPISicoobAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPISicoobAmbienteVM Producao { get; set; }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        [BsonIgnoreExtraElements]
        public class ConfigAPISicoobAmbienteVM
        {
            /// <summary>
            /// Credencial obtida no portal: "https://developers.sicoob.com.br/"
            /// </summary>
            public string Client_id { get; set; }

            /// <summary>
            /// Número que identifica o contrato do beneficiário no Sisbr.
            /// <para>- É obtido entrando em contato com a cooperativa, por meio do contrato de cobrança</para>
            /// </summary>
            public string NumeroCliente { get; set; }

            /// <summary>
            /// Número da Conta Corrente onde será realizado o crédito da liquidação do boleto.
            /// </summary>
            public string NumeroContaCorrente { get; set; }

            /// <summary>
            /// Chave PIX da empresa
            /// </summary>
            public string ChavePIX { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>Valor máximo: 2147483647</para>
            /// <para>Exemplo: 310000027</para> 
            /// </summary>
            public string NumeroProximaCobranca { get; set; }

            /// <summary>
            /// Configuração de WebHook Boletos habilitado
            /// <para>SIM/NÃO</para>
            /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
            /// </summary>
            [JsonIgnore]
            [ComVisible(false)]
            public string WebHookBoletoHabilitado { get; set; }

            /// <summary>
            /// Configuração de WebHook PIX habilitado
            /// <para>SIM/NÃO</para>
            /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
            /// </summary>
            [JsonIgnore]
            [ComVisible(false)]
            public string WebHookPIXHabilitado { get; set; }

            public bool IsValid()
            {
                return
                    !string.IsNullOrWhiteSpace(NumeroCliente) &&
                    !string.IsNullOrWhiteSpace(NumeroContaCorrente) &&
                    !string.IsNullOrWhiteSpace(Client_id) &&
                    !string.IsNullOrEmpty(NumeroProximaCobranca);
            }
        }
    }
}
