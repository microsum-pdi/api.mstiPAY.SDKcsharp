using api.mstiPAY.SDK.csharp.Entidades.Enums;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes.APIs
{
    /// <summary>
    /// **Configurações para integração com as API´s do Banco do Brasil**
    /// <para></para>
    ///  Documentação da API do Banco do Brasil
    ///  <para></para>
    ///  [Documentação](https://apoio.developers.bb.com.br/referency/post/5f9c2149f39b8500120ab13c).
    ///  <para></para>
    ///  [Dados fictícios para teste](https://apoio.developers.bb.com.br/referency/post/5ffc477c3b02bd0012ecaa1a).
    ///  
    /// <para></para>
    /// -----------------------------------------------------------------
    /// <para></para>
    /// - Para consumir as API´s do Banco do Brasil, é necessário se cadastrar como desenvolvedor no seguinte site, utilizando o CPF do correntista (da empresa que fará a integração com a "amiPay"): https://accounts.bb.com.br/conta.html?urlretorno=https:%2f%2fdevelopers.bb.com.br&amp;servico=cadastrar-nao-correntista
    /// <para></para>
    /// - Após isto, deve ser gerada uma nova aplicação para cada cliente que desejar acessar as API´s do banco do brasil.
    /// <para></para>
    /// - Após o cadastro, deve ser criada uma nova aplicação, e utilizar os dados da página "credenciais" da aplicação, para configurar o acesso feito pela "amiPay" no seguinte endpoint: ...amiPay/api/config
    /// <para></para>
    /// - Serão geradas, inicialmente, as credenciais para acesso apenas ao ambiente de teste(sandbox).
    /// <para></para>
    /// - Para colocar a empresa em produção, utilize as instruções da página: https://apoio.developers.bb.com.br/referency/post/6050dda3737e1c0012e2d00e
    /// </summary>
    [BsonIgnoreExtraElements]
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKConfigAPIBancoDoBrasilVM
    {
        /// <summary> 
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPIBancoDoBrasilAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPIBancoDoBrasilAmbienteVM Producao { get; set; }

        [ComVisible(true)]
        [ClassInterface(ClassInterfaceType.AutoDual)]
        [AutoGuid]
        [BsonIgnoreExtraElements]
        public class ConfigAPIBancoDoBrasilAmbienteVM
        {
            /// <summary> 
            /// Número do convênio de Cobrança do Cliente. 
            /// Identificador determinado pelo sistema Cobrança para controlar a emissão de boletos, liquidação, crédito de valores 
            /// ao Beneficiário e intercâmbio de dados com o cliente. 
            /// </summary> 
            public string NumeroConvenio { get; set; }

            /// <summary> 
            /// Características do serviço de boleto bancário e como ele deve ser tratado pelo banco 
            /// </summary> 
            public string NumeroCarteira { get; set; }

            /// <summary> 
            /// Número da variação da carteira do convênio de cobrança 
            /// </summary> 
            public string NumeroVariacaoCarteira { get; set; }

            /// <summary> 
            /// Identifica a característica dos boletos dentro das modalidades de cobrança existentes no banco. 
            /// 
            /// <para>01 - SIMPLES</para> 
            /// <para>04 - VINCULADA</para> 
            /// </summary> 
            public string CodigoModalidade { get; set; }

            /// <summary>
            /// Número da agência do beneficiário, sem o dígito verificador. Ex: 452
            /// </summary>
            public string Agencia { get; set; }

            /// <summary>
            /// Número da conta do beneficiário, sem o dígito verificador. Ex: 123873
            /// </summary>
            public string Conta { get; set; }

            /// <summary> 
            /// É a credencial para acionar as APIS do Banco do Brasil 
            /// </summary> 
            public string Application_key { get; set; }

            /// <summary> 
            /// É o identificador público e único no OAuth do Banco do Brasil 
            /// </summary> 
            public string Client_id { get; set; }

            /// <summary> 
            /// É conhecido apenas para sua aplicação e o servidor de autorização.<para></para> 
            /// Por isso, tome muito cuidado com seu armazenamento.<para></para> 
            /// Em caso de suspeita de fraude, deverá acessar suas Credenciais dentro da sua Aplicação e realizar a troca do mesmo<para></para> 
            /// </summary> 
            public string Client_secret { get; set; }

            /// <summary>
            /// Chave PIX da empresa
            /// </summary>
            public string ChavePIX { get; set; }

            /// <summary>
            /// Número sequencial, utilizado para a geração do "numeroTituloCliente" (correspondente ao NOSSO NÚMERO)
            /// <para>Exemplo: 3100000275</para> 
            /// 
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

        public bool IsValid(EPaySDKTipoAmbiente Ambiente)
        {
            if (Ambiente == EPaySDKTipoAmbiente.Produção)
            {
                return Producao != null ||
                    !string.IsNullOrEmpty(Producao?.NumeroConvenio) ||
                    !string.IsNullOrEmpty(Producao?.NumeroCarteira) ||
                    !string.IsNullOrEmpty(Producao?.NumeroVariacaoCarteira) ||
                    !string.IsNullOrEmpty(Producao?.CodigoModalidade) ||
                    !string.IsNullOrEmpty(Producao?.Agencia) ||
                    !string.IsNullOrEmpty(Producao?.Conta) ||
                    !string.IsNullOrEmpty(Producao?.Application_key) ||
                    !string.IsNullOrEmpty(Producao?.Client_id) ||
                    !string.IsNullOrEmpty(Producao?.Client_secret);
            }
            else
            {
                return Homologacao != null ||
                    !string.IsNullOrEmpty(Homologacao?.NumeroConvenio) ||
                    !string.IsNullOrEmpty(Homologacao?.NumeroCarteira) ||
                    !string.IsNullOrEmpty(Homologacao?.NumeroVariacaoCarteira) ||
                    !string.IsNullOrEmpty(Homologacao?.CodigoModalidade) ||
                    !string.IsNullOrEmpty(Homologacao?.Agencia) ||
                    !string.IsNullOrEmpty(Homologacao?.Conta) ||
                    !string.IsNullOrEmpty(Homologacao?.Application_key) ||
                    !string.IsNullOrEmpty(Homologacao?.Client_id) ||
                    !string.IsNullOrEmpty(Homologacao?.Client_secret);
            }
        }
    }
}