using Newtonsoft.Json;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// **Processo de Obtenção de Credenciais em Produção para as APIs do Bradesco**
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
    /// 
    /// <para></para>
    /// 
    /// **Observações:**
    /// 
    /// <para></para>
    /// 
    /// - O gerente bancário atua como intermediário entre o cliente e a equipe de Cash(suporte/desenvolvimento) das APIs do Bradesco.Ele será responsável por abrir uma demanda interna para a obtenção das credenciais.Esse processo é um procedimento padrão do banco e não pode ser contornado.
    /// 
    /// <para></para>
    /// 
    /// - Para a geração das credenciais, o Bradesco exige que o cliente possua um Certificado Digital com validade superior a 4 meses e inferior a 3 anos. Durante o processo de obtenção das credenciais, a equipe do Bradesco solicitará o envio da chave pública do Certificado Digital.
    /// </summary>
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
            public long NumeroProximaCobranca { get; set; }

            /// <summary>
            /// Configuração de WebHook PIX habilitado
            /// <para>SIM/NÃO</para>
            /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
            /// </summary>
            [JsonIgnore]
            public string WebHookPIXHabilitado { get; set; }
        }
    }
}
