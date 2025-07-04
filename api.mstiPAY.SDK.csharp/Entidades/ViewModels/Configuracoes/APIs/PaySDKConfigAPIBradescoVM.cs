using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// **Obtenção de Credenciais em Produção para API PIX do Bradesco**
    /// 
    /// <para>
    /// 
    /// - Todo o processo para utilização da API PIX do Bradesco em ambiente de produção 
    /// pode ser realizado através do [Portal do Desenvolvedor](https://developers.bradesco.com.br/#).
    /// 
    /// - A equipe do Bradesco disponibiliza esse [Manual](https://developers.bradesco.com.br/documents/8a2e90679778c1f901978344eb297e50#iss=https%3A%2F%2Flogin.axway.com%2Fauth%2Frealms%2FBroker) 
    /// com passo a passo do processo que deve ser realizado via Portal do Desenvolvedor.
    /// 
    /// </para>
    /// 
    /// **Obtenção de Credenciais em Produção para API Cobrança do Bradesco**
    /// 
    /// <para></para>
    /// 
    /// Para obter as credenciais de acesso ao ambiente de Produção das APIs do Bradesco, o cliente
    /// deve seguir os seguintes passos:
    /// 
    /// <para></para>
    /// 
    /// 1. Contato com o gerente bancário
    /// 
    /// <para></para>
    /// 
    /// - O cliente deve entrar em contato com seu gerente bancário manifestando interesse em utilizar as APIs do Bradesco.
    /// 
    /// <para></para>  
    /// 
    /// - Após esse contato, o gerente bancário será responsável por abrir uma demanda interna junto à equipe de Cash do Bradesco(responsável pela integração com as APIs).
    /// 
    /// <para></para>
    /// 
    /// - Assim que a demanda for aberta, o responsável da equipe de Cash entrará em contato com o cliente via e-mail.
    /// 
    /// <para></para>
    /// 
    /// 2. Contato com a equipe de Cash
    /// 
    /// <para></para>
    /// 
    /// - Na comunicação com a equipe de Cash, o cliente deve solicitar as credenciais Client Key e Client Secret para integração com as APIs em ambiente de Produção(Registro de boletos simples e Registro de boletos híbridos).
    /// 
    /// <para></para>
    /// 
    /// - Caso o cliente não tenha essas informações, também é necessário solicitar os dados da conta a serem utilizados, como Carteira, Agência e Conta.
    ///
    /// <para></para>
    /// 
    /// - No contato com a equipe de Cash, deve-se mencionar que a implementação será realizada por meio da API AMIPay, desenvolvida pela empresa Microsum Tecnologia (CNPJ: 05.462.662/0001-05).
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPIBradescoVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPIBradescoAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPIBradescoAmbienteVM Producao { get; set; }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        [BsonIgnoreExtraElements]
        public class ConfigAPIBradescoAmbienteVM
        {
            public string Client_Key_API_Cobranca { get; set; }

            public string Client_Secret_API_Cobranca { get; set; }

            public string Client_Id_API_PIX { get; set; }

            public string Client_Secret_API_PIX { get; set; }

            public string Carteira { get; set; }

            /// <summary>
            /// Se houver Dígito verificador deve ser Preechido no formato (1111-1)
            /// </summary>
            public string Agencia { get; set; }

            /// <summary>
            /// Se houver DV (Dígito verificador) deve ser Preechido no formato (123456-1)
            /// </summary>
            public string Conta { get; set; }

            /// <summary>
            /// Chave PIX da empresa
            /// </summary>
            public string ChavePIX { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>Limite de 11 caracteres</para>
            /// <para>Exemplo: 3100000275</para> 
            /// </summary>
            public string NumeroProximaCobranca { get; set; }

            /// <summary>
            /// Configuração de WebHook PIX habilitado
            /// <para>SIM/NÃO</para>
            /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
            /// </summary>
            [JsonIgnore]
            [ComVisible(false)]
            public string WebHookPIXHabilitado { get; set; }
        }
    }
}
