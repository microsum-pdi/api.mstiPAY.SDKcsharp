using MongoDB.Bson.Serialization.Attributes;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    [JsonSchemaExtensionData("example",
    @"{
        ""UrlNotificacaoQuitacao"": ""http://192.168.1.250:8080/msti.newpro.WSSecurity/api/gruposempresariais/estabelecimentos/Faturas/webhook"",
        ""ConfigCartaoOnlineCielo_API_3_0"":{
            ""MerchantId"": ""4677aec3-9703-4e4e-a5a1-5ea0a23b282c"",
            ""MerchantKey"": ""HYXVNJZMBIQDHCYVTDKYTXISIWEWGAGRWRDGBQLY""
        },
        ""ConfigAPIBancoDoBrasil"": {      
            ""Homologacao"": {
                ""NumeroConvenio"": ""3128557"",
                ""NumeroCarteira"": ""17"",
                ""NumeroVariacaoCarteira"": ""35"",
                ""CodigoModalidade"": ""1"",
                ""Agencia"": ""452"",
                ""Conta"": ""123873"",
                ""Application_key"": ""835f0bce1b8a7dbaf5a6e55a0ddea4ad"",
                ""Client_id"": ""eyJpZCI6ImY3ZCIsImNvZGlnb1B1YmxpY2Fkb3IiOjAsImNvZGlnb1NvZnR3YXJlIjo3NTAwMiwic2VxdWVuY2lhbEluc3RhbGFjYW8iOjF9"",
                ""Client_secret"": ""eyJpZCI6ImI2OTJmZTEtY2Q1MC00YWRlLThmYjAtNTMxZDkwNTAzZDM3MDAiLCJjb2RpZ29QdWJsaWNhZG9yIjowLCJjb2RpZ29Tb2Z0d2FyZSI6NzUwMDIsInNlcXVlbmNpYWxJbnN0YWxhY2FvIjoxLCJzZXF1ZW5jaWFsQ3JlZGVuY2lhbCI6MSwiYW1iaWVudGUiOiJob21vbG9nYWNhbyIsImlhdCI6MTY5NTgxODM4MzM0N30"",
                ""ChavePix"": ""95127446000198"",
                ""NumeroProximaCobranca"": ""3200000433""
            },
            ""Producao"": {
                ""NumeroConvenio"": ""3128557"",
                ""NumeroCarteira"": ""17"",
                ""NumeroVariacaoCarteira"": ""35"",
                ""CodigoModalidade"": ""1"",
                ""Agencia"": ""452"",
                ""Conta"": ""123873"",
                ""Application_key"": ""string"",
                ""Client_id"": ""string"",
                ""Client_secret"": ""string"",
                ""ChavePix"": ""95127446000198"",
                ""NumeroProximaCobranca"": ""1""
            }
        },
        ""ConfigAPIBradesco"": {
            ""Homologacao"": {
                ""ClientKey_API_Cobranca"": ""a6066311-59f4-46d7-af55-9c4e257e280a"",
                ""ClientSecret_API_Cobranca"": ""8d33949d-197b-4430-b7a5-eb30a887e010"",
                ""Clientd_API_PIX"": ""ed7f39db-50a6-4377-a590-20172d362a28"",
                ""ClientSecret_API_PIX"": ""91be5f51-7f2e-4298-8e48-fabdc23c313e"",
                ""ClientId_API_Extrato"": ""87380e41-e8bf-454b-8449-9bcfcd02cb67"",
                ""ClientSecret_API_Extrato"": ""920c9390-533b-4e93-bcf9-d3433d9c69b9"",
                ""Carteira"": ""09"",
                ""Agencia"": ""2856"",
                ""Conta"": ""222652-9"",
                ""ChavePix"": ""b3bdd4e4-7cdc-41c1-bd70-7842d987d79f"",
                ""NumeroProximaCobranca"": ""50000000000""
            },
            ""Producao"": {
                ""ClientKey_API_Cobranca"": ""string"",
                ""ClientSecret_API_Cobranca"": ""string"",
                ""ClientId_API_PIX"": ""string"",
                ""ClientSecret_API_PIX"": ""string"",
                ""ClientId_API_Extrato"": ""string"",
                ""ClientSecret_API_Extrato"": ""string"",
                ""Carteira"": ""09"",
                ""Agencia"": ""2856"",
                ""Conta"": ""222652-9"",
                ""ChavePix"": ""string"",
                ""NumeroProximaCobranca"": ""1""
            }
        },
        ""ConfigAPISicoob"": {
            ""Homologacao"": {
                ""Client_id"": ""9b5e603e428cc477a2841e2683c92d21"",
                ""NumeroCliente"": ""25546454"",
                ""NumeroContaCorrente"": ""0"",
                ""ChavePIX"": ""7d9f0335-8dcc-4054-9bf9-0dbd61d36906"",
                ""NumeroProximaCobranca"": ""50000000""
            },
            ""Producao"": {
                ""Client_id"": ""string"",
                ""NumeroCliente"": ""string"",
                ""NumeroContaCorrente"": ""0"",
                ""ChavePIX"": ""string"",
                ""NumeroProximaCobranca"": ""1""
            }
        },
        ""ConfigAPISicredi"": {
            ""Homologacao"": {
                ""CodigoBeneficiario"": ""12345"",
                ""Password"": ""teste123"",
                ""ApiKey"": ""7c71e845-658e-4882-b386-0706507bee38"",
                ""Cooperativa"": ""6789"",
                ""Posto"": ""03"",
                ""NumeroProximaCobranca"": ""10000""
            },
            ""Producao"": {
                ""CodigoBeneficiario"": ""string"",
                ""Password"": ""string"",
                ""ApiKey"": ""string"",
                ""Cooperativa"": ""0"",
                ""Posto"": ""0"",
                ""NumeroProximaCobranca"": ""10000""
            }
        },
        ""ConfigAPISantander"": {
            ""Homologacao"": {
                ""NumeroConvenio"": ""1234567"",
                ""Agencia"": ""0001"",
                ""Conta"": ""000011112222"",
                ""ClientId"": ""GZLzgMVg2bRH6NNv83dKTiVEODaUn20B"",
                ""ClientSecret"": ""K52WiNkNPUSwFbM5"",
                ""ChavePix"": ""suachavepix@email.com.br"",
                ""TipoChavePix"": ""EMAIL"",
                ""NumeroProximaCobranca"": ""50000000000""
            },
            ""Producao"": {
                ""NumeroConvenio"": ""1234567"",
                ""Agencia"": ""0001"",
                ""Conta"": ""000011112222"",
                ""ClientId"": ""string"",
                ""ClientSecret"": ""string"",
                ""ChavePix"": ""suachavepix@email.com.br"",
                ""TipoChavePix"": ""EMAIL"",
                ""NumeroProximaCobranca"": ""50000000000""
            }
        },
        ""ConfigAPIC6Bank"": {
            ""Homologacao"": {
                ""ClientId"": ""4c9463a2-be03-44c9-bfeb-6e600bc52714"", 
                ""ClientSecret"": ""r9bvjJZazBszu3mBXmaMGo1mpOesdz34""
            },
            ""Producao"": {
                ""ClientId"": ""string"", 
                ""ClientSecret"": ""string""
            }
        }
    }")]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfiguracoesViewModel 
    {
        public PaySDKConfiguracoesViewModel()
        {
            ConfigCartaoOnlineCielo_API_3_0 = new PaySDKConfigCartaoOnlineCielo_API_3_0_VM();
            ConfigAPIBancoDoBrasil = new PaySDKConfigAPIBancoDoBrasilVM();
            ConfigAPIBradesco = new PaySDKConfigAPIBradescoVM();
            ConfigAPISicoob = new PaySDKConfigAPISicoobVM();
            ConfigAPISicredi = new PaySDKConfigAPISicrediVM();
            ConfigAPISantander = new PaySDKConfigAPISantanderVM();
            ConfigAPIC6Bank = new PaySDKConfigAPIC6BankVM();
        }

        /// <summary>
        /// Esta url será acionada pela amiPay, sempre que um pagamento for baixado
        /// A finalidade é fazer a conciliação automática, em tempo real das quitações
        /// </summary>
        public string UrlNotificacaoQuitacao { get; set; }

        /// <summary>
        /// Configuração da integração com a API ECOMMERCE da Cielo
        /// </summary>
        public PaySDKConfigCartaoOnlineCielo_API_3_0_VM ConfigCartaoOnlineCielo_API_3_0 { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do Banco do Brasil
        /// </summary>
        public PaySDKConfigAPIBancoDoBrasilVM ConfigAPIBancoDoBrasil { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do Bradesco
        /// </summary>
        public PaySDKConfigAPIBradescoVM ConfigAPIBradesco { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do Sicoob
        /// </summary>
        public PaySDKConfigAPISicoobVM ConfigAPISicoob { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do Sicredi
        /// </summary>
        public PaySDKConfigAPISicrediVM ConfigAPISicredi { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do Santander
        /// </summary>
        public PaySDKConfigAPISantanderVM ConfigAPISantander { get; set; }

        /// <summary>
        /// Configuração da integração com as APIs do C6Bank
        /// </summary>
        public PaySDKConfigAPIC6BankVM ConfigAPIC6Bank { get; set; }

        [ComVisible(false)]
        public bool IsValid()
        {
            return ConfigCartaoOnlineCielo_API_3_0 != null &&
                   ConfigAPIBancoDoBrasil != null &&
                   ConfigAPIBradesco != null &&
                   ConfigAPISicoob != null &&
                   ConfigAPISicredi != null &&
                   ConfigAPISantander != null && 
                   ConfigAPIC6Bank != null;
        }
    }
}