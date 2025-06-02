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
            /// Código do convênio de cobrança do cliente, utilizado para identificação do beneficiário junto ao banco.
            /// <para></para>
            /// <b>Atenção:</b> embora o código do convênio possa ser apresentado com 20 caracteres em sistemas como o Internet Banking, 
            /// para integrações via API Santander, deve-se considerar apenas os 7 dígitos numéricos finais que identificam o beneficiário.
            /// <para></para>
            /// <b>Exemplos:</b>
            /// <list type="bullet">
            /// <item>
            /// <description>Convênio completo: 00332271001912345674 → Código a ser informado: 1234567</description>
            /// </item>
            /// <item>
            /// <description>Convênio completo: 00333689001901123447 → Código a ser informado: 0112344</description>
            /// </item>
            /// <item>
            /// <description>Convênio completo: 00330001001900556778 → Código a ser informado: 0055677</description>
            /// </item>
            /// </list>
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
