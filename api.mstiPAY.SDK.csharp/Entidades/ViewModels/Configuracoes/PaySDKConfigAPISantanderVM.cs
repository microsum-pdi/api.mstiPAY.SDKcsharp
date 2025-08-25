using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes
{
    /// <summary>
    /// **Para consumir a API de Cobrança do Banco Santander em ambiente de produção**
    /// <para></para>
    /// **e obter as credenciais de acesso, é necessário seguir os seguintes passos:**
    /// 
    /// <para></para>
    /// 
    /// 1. O cliente deve acessar o [Portal do Desenvolvedor](https://developer.santander.com.br/login) utilizando os dados da sua conta PJ associada ao 
    /// Banco Santander. Para isso clicar em "Entrar como administrador" na tela de login e seguir os passos indicados.
    /// 
    /// <para></para>
    /// 
    /// 2. Após logar no portal, o cliente deve Criar uma aplicação com parceiro em produção, esse fluxo é bem intuitivo 
    /// dentro do portal do desenvolvedor, o Santander disponibiliza um manual explicando esse processo dentro do portal, 
    /// para acessar esse manual basta estar logado no portal, acessar a página [Documentos de apoio](https://developer.santander.com.br/logged/support-documents)
    /// e realizar o download do manual "Manual de Instruções - Área logada", esse manual possui o tópico "Criar aplicação com parceiro em produção".
    /// 
    /// <para></para>
    /// 
    /// 3. Após criar a aplicação em produção o cliente poderá acessar dentro do portal as credenciais necessárias para realizar 
    /// a configuração da integração da api.Pay com a API Cobrança do Santander.
    /// 
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPISantanderVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public PaySDKConfigAPISantanderAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public PaySDKConfigAPISantanderAmbienteVM Producao { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPISantanderAmbienteVM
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
        /// Agência (4 dígitos somente numéricos) Ex: 1234
        /// <para></para>
        /// Utilizado para consulta de Extrato Bancário
        /// </summary>
        public string Agencia { get; set; }

        /// <summary>
        /// Conta (12 dígitos somente numéricos) Ex: 000111222333
        /// <para></para>
        /// Utilizado para consulta de Extrato Bancário
        /// </summary>
        public string Conta { get; set; }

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
        /// <para>ID Workspace Cobrança</para>
        /// Identificador da Workspace no Hub de Cobrança<para></para>
        /// Essa config é obtida ao cadastrar o Workspace na API Santander, e deve ser utlizada para fazer as requisições à API de Cobrança. <para></para>
        /// O Webhook é cadastrado juntamente à workspace. <para></para>
        /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
        /// </summary>
        [JsonIgnore]
        [ComVisible(false)]
        public string IdWorkspaceCobranca { get; set; }

        /// <summary>
        /// <para>ID Workspace Pagamentos</para>
        /// Identificador da Workspace no Hub de Pagamentos<para></para>
        /// Essa config é obtida ao cadastrar o Workspace na API Santander, e deve ser utlizada para fazer as requisições à API de Pagamentos. <para></para>
        /// *OBS.: CONFIGURAÇÃO MANUSEADA SOMENTE PELA API.PAY, O USUÁRIO NÃO TEM ACESSO.
        /// </summary>
        [JsonIgnore]
        [ComVisible(false)]
        public string IdWorkspacePagamentos { get; set; }

        /// <summary>
        /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos. 
        /// <para>Código numérico de até 13 posições, para a identificação do boleto no Banco.</para>
        /// <para>Exemplo: 310000027</para> 
        /// </summary>
        public string NumeroProximaCobranca { get; set; }

        [ComVisible(false)]
        public bool IsValid()
        {
            return
                !string.IsNullOrWhiteSpace(NumeroConvenio) &&
                !string.IsNullOrWhiteSpace(ClientId) &&
                !string.IsNullOrWhiteSpace(ClientSecret) &&
                !string.IsNullOrEmpty(NumeroProximaCobranca);
        }
    }
}
