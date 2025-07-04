using MongoDB.Bson.Serialization.Attributes;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// **Para consumir a API de Cobrança do Banco Sicredi em ambiente de produção**
    /// <para></para>
    /// **e obter as credenciais de acesso, é necessário seguir os seguintes passos:**
    /// 
    /// <para></para>
    /// 
    /// 1. O associado deve contratar o produto de Cobrança com o(a) Gerente de Conta, optando pela modalidade API(Cobrança Online). 
    /// Ao contratar o produto, será gerada a credencial "código do beneficiário", que será utilizada na configuração da api.Pay.
    /// 
    /// <para></para>
    /// 
    /// 2. Acessar o [Portal do Desenvolvedor](https://developer.sicredi.com.br/api-portal/pt-br) e criar uma nova APP para ambiente de produção, 
    /// seguindo o caminho: Minha Conta > Minhas Apps > Cadastrar nova App.
    /// 
    /// <para></para>
    /// 
    /// 3. Ainda no Portal do Desenvolvedor, após cadastrar a APP de Produção, 
    /// será necessário abrir um chamado solicitando a geração do Access Token de Produção. 
    /// Seguindo o caminho: Suporte > Abra um Chamado > Escolher o tipo "API Cobraça Boletos" > Escolher o motivo "Solicitar Acess Token", 
    /// e preecher os demais campos.Esse Access Token será utilizado na configuração da api.Pay, no campo ApiKey.
    /// 
    /// <para></para>
    /// 
    /// 4. O associado deve acessar o Internet Banking pela conta vinculada ao convênio de Cobrança 
    /// e seguir o caminho: Cobrança > Código de Acesso > Gerar. 
    /// Esse menu é disponibilizado apenas para beneficiários que possuem a modalidade API (Cobrança Online) habilitada em seu convênio. 
    /// O código de acesso gerado deverá ser utilizado na configuração da api.Pay, no campo password.
    /// 
    /// <para></para>
    /// 
    /// Após seguir esses passos, juntamente com os dados da sua conta (Cooperativa e Posto/Agencia) 
    /// o cliente estará pronto para configurar a integração com API Cobrança do Sicredi no endpoint da api.Pay (../api/config) 
    /// e utilizar a integração em ambiente de Produção.
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [BsonIgnoreExtraElements]
    public class PaySDKConfigAPISicrediVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPISicrediAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPISicrediAmbienteVM Producao { get; set; }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        [BsonIgnoreExtraElements]
        public class ConfigAPISicrediAmbienteVM
        {
            /// <summary>
            /// Código de convênio - Código gerado no momento da contratação do produto Cobrança na sua agência.
            /// </summary>
            public string CodigoBeneficiario { get; set; }

            /// <summary>
            /// Código de Acesso gerado no Internet Banking - Utilizado para autenticação
            /// </summary>
            public string Password { get; set; }

            /// <summary>
            /// Access token gerado no portal do desenvolvedor - Utilizado para autenticação e para requisições
            /// </summary>
            public string ApiKey { get; set; }

            /// <summary>
            /// Código da cooperativa do beneficiário
            /// </summary>
            public string Cooperativa { get; set; }

            /// <summary>
            /// Código da agência do beneficiário
            /// </summary>
            public string Posto { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do NOSSO NÚMERO dos boletos
            /// <para>(livre escolha, de 00000 a 99999)</para>
            /// </summary>
            public string NumeroProximaCobranca { get; set; }
        }
    }
}
