namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    public class PaySDKConfigAPIBancoDoBrasilVM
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
        /// Configurações do ambiente de teste (sandbox) 
        /// </summary> 
        public ConfigAPIBancoDoBrasilAmbienteVM Homologacao { get; set; }

        /// <summary> 
        /// Configurações do ambiente de produção 
        /// </summary> 
        public ConfigAPIBancoDoBrasilAmbienteVM Producao { get; set; }

        public class ConfigAPIBancoDoBrasilAmbienteVM
        {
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
            /// Número sequencial, utilizado para a geração do "numeroTituloCliente" (correspondente ao NOSSO NÚMERO)
            /// <para>Exemplo: 3100000275</para> 
            /// 
            /// </summary>
            public long NumeroProximaCobranca { get; set; }

        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(NumeroConvenio) ||
                   !string.IsNullOrEmpty(NumeroCarteira) ||
                   !string.IsNullOrEmpty(NumeroVariacaoCarteira) ||
                   !string.IsNullOrEmpty(CodigoModalidade) ||
                   !string.IsNullOrEmpty(Agencia) ||
                   !string.IsNullOrEmpty(Conta);
        }

        public bool IsValidHomologacao()
        {
            return Homologacao != null ||
                   !string.IsNullOrEmpty(Homologacao.Application_key) ||
                   !string.IsNullOrEmpty(Homologacao.Client_id) ||
                   !string.IsNullOrEmpty(Homologacao.Client_secret);
        }

        public bool IsValidProducao()
        {
            return Producao != null ||
                   !string.IsNullOrEmpty(Producao.Application_key) ||
                   !string.IsNullOrEmpty(Producao.Client_id) ||
                   !string.IsNullOrEmpty(Producao.Client_secret);
        }
    }
}