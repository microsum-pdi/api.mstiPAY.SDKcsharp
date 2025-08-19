using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRetornoConsultaBoletosCobrancaResumidoVM
    {
        /// <summary>
        /// Número de identificação do boleto (correspondente ao NOSSO NÚMERO), no formato STRING, com 20 dígitos. 
        /// <para></para>
        /// 
        /// Corresponde aos campos numeroTituloCliente (requisição do registro do boleto), numero (resposta do registro) e id (detalhamento do boleto).
        /// </summary>
        public string numeroBoleto { get; set; }

        /// <summary>
        /// Data de registro do boleto (ex.: 01.05.2020)
        /// </summary>
        public string dataRegistro { get; set; }

        /// <summary>
        /// Data de vencimento do boleto (ex.: 01.05.2020)
        /// </summary>
        public string dataVencimento { get; set; }

        /// <summary>
        /// Valor do boleto no registro
        /// </summary>
        public string valorOriginal { get; set; }

        /// <summary>
        /// Número da carteira do convênio de cobrança
        /// </summary>
        public int carteiraConvenio { get; set; }

        /// <summary>
        /// Número da variação da carteira do convênio de cobrança
        /// </summary>
        public int variacaoCarteiraConvenio { get; set; }

        /// <summary>
        /// Código da situação atual do boleto:
        /// <para></para>
        /// 
        /// Domínios: 
        /// <para></para>
        /// 
        /// <para>01 - NORMAL</para>
        /// <para>02 - MOVIMENTO CARTORIO</para>
        /// <para>03 - EM CARTORIO</para>
        /// <para>04 - TITULO COM OCORRENCIA DE CARTORIO</para>
        /// <para>05 - PROTESTADO ELETRONICO</para>
        /// <para>06 - LIQUIDADO</para>
        /// <para>07 - BAIXADO</para>
        /// <para>08 - TITULO COM PENDENCIA DE CARTORIO</para>
        /// <para>09 - TITULO PROTESTADO MANUAL</para>
        /// </summary>
        public int codigoEstadoTituloCobranca { get; set; }

        /// <summary>
        /// Texto da situação atual do boleto.
        /// 
        /// Possíveis valores de retorno:
        /// 
        /// <para>NORMAL</para>
        /// <para>MOVIMENTO CARTORIO</para>
        /// <para>EM CARTORIO</para>
        /// <para>TITULO COM OCORRENCIA DE CARTORIO</para>
        /// <para>PROTESTADO ELETRONICO</para>
        /// <para>LIQUIDADO</para>
        /// <para>BAIXADO</para>
        /// <para>TITULO COM PENDENCIA DE CARTORIO</para>
        /// <para>TITULO PROTESTADO MANUAL</para>
        /// </summary>
        public string estadoTituloCobranca { get; set; }

        /// <summary>
        /// Código do contrato entre o Banco do Brasil e a empresa cliente
        /// </summary>
        public string contrato { get; set; }

        /// <summary>
        /// Data do evento que baixou, protestou ou liquidou o boleto.
        /// <para></para>
        /// No caso de títulos vigentes, ainda que vencidos, equivale a data de registro.
        /// </summary>
        public string dataMovimento { get; set; }

        /// <summary>
        /// Data do crédito dos valores ao beneficiário
        /// </summary>
        public string dataCredito { get; set; }

        /// <summary>
        /// Valor atualizado do boleto
        /// </summary>
        public string valorAtual { get; set; }

        /// <summary>
        /// Valor pago pelo pagador/sacado
        /// </summary>
        public string valorPago { get; set; }
    }
}
