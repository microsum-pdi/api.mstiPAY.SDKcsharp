using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// 
    /// </summary>
    public class PaySDKConfigAPISantanderVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPISantanderAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPISantanderAmbienteVM Producao { get; set; }

        public class ConfigAPISantanderAmbienteVM
        {
            /// <summary>
            /// Código do Convênio de Cobrança do Cliente. 
            /// <para></para>
            /// OBS.: Apesar de em alguns contextos o código do convênio de Cobrança mantido em Banco e Cliente ser informado com 20 caracteres (no Internet Banking, por exemplo), 
            /// nas requisições realizadas para API Santander, deve-se utilizar apenas os 7 algarismos que representam o código do beneficiário:
            /// <para></para>
            /// - Ex1: Convênio completo: 00332271001912345674 Convenio a ser informado na Configuração: 1234567
            /// <para></para>
            /// - Ex2: Convênio completo: 00333689001901123447 Convenio a ser informado na Configuração: 0112344
            /// <para></para>
            /// - Ex3: Convênio completo: 00330001001900556778 Convenio a ser informado na Configuração: 0055677
            /// </summary>
            public string NumeroConvenio { get; set; }

            /// <summary>
            /// Credencial obtida no Portal do Desenvolvedor
            /// </summary>
            public string ClientId { get; set; }

            /// <summary>
            /// Credencial obtida no Portal do Desenvolvedor
            /// </summary>
            public string ClientSecret { get; set; }

            /// <summary>
            /// Chave PIX cadastrada no Banco Santander (no mesmo CNPJ do convênio de Cobrança)
            /// <para>Utilizado para geração do QrCode do boleto</para>
            /// </summary>
            public string ChavePIX { get; set; }

            /// <summary>
            /// Tipo de chave PIX cadastrada no Banco Santander. <para></para>
            /// Informar:
            /// <para>- CPF</para>
            /// <para>- CNPJ</para>
            /// <para>- CELULAR</para>
            /// <para>- EMAIL</para>
            /// <para>- EVP</para>
            /// </summary>
            public string TipoChavePix { get; set; }

            /// <summary>
            /// Identificador da Workspace no Hub <para></para>
            /// Essa config é obtida ao cadastrar o Workspace na API Santander, e deve ser utlizada para fazer as requisições à API. <para></para>
            /// O Webhook é cadastrado juntamente à workspace. <para></para>
            /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
            /// </summary>
            [JsonIgnore]
            public string WorkspaceId { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos. 
            /// <para>Código numérico de até 13 posições, para a identificação do boleto no Banco.</para>
            /// <para>Exemplo: 310000027</para> 
            /// </summary>
            public long NumeroProximaCobranca { get; set; }

            public bool IsValid()
            {
                return
                    !string.IsNullOrWhiteSpace(NumeroConvenio) &&
                    !string.IsNullOrWhiteSpace(ClientId) &&
                    !string.IsNullOrWhiteSpace(ClientSecret) &&
                    NumeroProximaCobranca > 0;
            }
        }
    }
}
