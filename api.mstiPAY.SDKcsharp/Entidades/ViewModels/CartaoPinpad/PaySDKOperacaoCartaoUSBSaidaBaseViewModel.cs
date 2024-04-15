using api.mstiPAY.SDKcsharp.Entidades.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.CartaoPinpad
{
    public class PaySDKOperacaoCartaoUSBSaidaBaseViewModel
    {
        [JsonIgnore]
        public string id { get; set; }


        /// <summary>
        /// SISTEMA a ser utilizada: Elgin, PayGo
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaySDKFinanceira SISTEMA { get; set; }


        /// <summary>
        /// Ambiente Produção ou homologação utilizar AmbientePay
        /// </summary>
        public string Ambiente { get; set; }


        /// <summary>
        /// Data da operação
        /// </summary>
        public DateTime Data { get; set; } = DateTime.Now;


        /// <summary>
        /// Hora da operação
        /// </summary>
        public string Hora { get; set; }


        /// <summary>
        /// Código do estabelecimento na operadora
        /// </summary>
        public string Estabelecimento { get; set; }


        /// <summary>
        /// Número do Terminal registrado na operadora
        /// </summary>
        public string Terminal { get; set; }



        /// <summary>
        /// Nome da rede
        /// </summary>
        public string Operadora { get; set; }



        /// <summary>
        /// (Nome do Cartão/Serviço)
        /// </summary>
        public string Bandeira { get; set; }


        /// <summary>
        /// Tipo da Operação
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public EPaySDKCartaoTipoOperacao Tipo { get; set; }



        /// <summary>
        /// NSU da operação
        /// </summary>
        public string NSU { get; set; }



        /// <summary>
        /// Código de controle da operação
        /// </summary>
        public string Controle { get; set; }


        /// <summary>
        /// Operações de pagamento e cancelamento
        /// </summary>
        public decimal Valor { get; set; }



        /// <summary>
        /// Quantidade de parcelas
        /// </summary>
        public int Parcelas { get; set; } = 1;


        /// <summary>
        /// Número da autorização retornado pela operadora
        /// </summary>
        public string Autorizacao { get; set; }


        /// <summary>
        /// Utilizado para mensagens de erro ou sucesso da operacao
        /// </summary>
        public string Mensagem { get; set; }



        /// <summary>
        /// Resultado da operação, utilizar a constante: SituacaoPay
        /// </summary>
        public string SITUACAO { get; set; }
    }
}