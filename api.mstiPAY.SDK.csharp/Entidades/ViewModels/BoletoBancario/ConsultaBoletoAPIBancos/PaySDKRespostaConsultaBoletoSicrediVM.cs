using System;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario.ConsultaBoletoAPIBancos
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRespostaConsultaBoletoSicrediVM
    {
        /// <summary>
        /// Linha digitável do boleto
        /// </summary>
        public string LinhaDigitavel { get; set; }

        /// <summary>
        /// Código de barras do boleto
        /// </summary>
        public string CodigoBarras { get; set; }

        /// <summary>
        /// Tipo de carteira.
        /// <para>Podendo ser:</para>
        /// <para>A – SIMPLES</para>
        /// <para>B – CAUCIONADA</para>
        /// <para>C – DESCONTADA</para>
        /// <para>D – VINCULADA</para>
        /// </summary>
        public string Carteira { get; set; }

        /// <summary>
        /// Seu Número
        /// </summary>
        public string SeuNumero { get; set; }

        /// <summary>
        /// Nosso Número
        /// </summary>
        public string NossoNumero { get; set; }

        /// <summary>
        /// Dados do pagador
        /// </summary>
        public PagadorSicredi Pagador { get; set; }

        /// <summary>
        /// Dados do beneficiário final
        /// </summary>
        public BeneficiarioFinalSicredi BeneficiarioFinal { get; set; }

        /// <summary>
        /// Data de emissão do boleto
        /// </summary>
        public string DataEmissao { get; set; }
        
        /// <summary>
        /// Data de vencimento do boleto
        /// </summary>
        public string DataVencimento { get; set; }

        /// <summary>
        /// Valor nominal do boleto
        /// </summary>
        public decimal ValorNominal { get; set; }

        /// <summary>
        /// Situação do boleto.
        /// <para>Podendo ser:</para>
        /// <para>- EM CARTEIRA</para>
        /// <para>- EM CARTEIRA PIX</para>
        /// <para>- VENCIDO</para>
        /// <para>- LIQUIDADO</para>
        /// <para>- LIQUIDADO CARTORIO</para>
        /// <para>- LIQUIDADO REDE</para>
        /// <para>- LIQUIDADO COMPE</para>
        /// <para>- LIQUIDADO PIX</para>
        /// <para>- LIQUIDADO CHEQUE</para>
        /// <para>- BAIXADO POR SOLICITACAO</para>
        /// <para>- PROTESTADO</para>
        /// <para>- EM CARTORIO</para>
        /// <para>- NEGATIVADO</para>
        /// <para>- AGUARDANDO ENTRADA EM CARTORIO</para>
        /// <para>- AGUARDANDO SUSTACAO DE CARTORIO</para>
        /// <para>- REJEITADO</para>
        /// </summary>
        public string Situacao { get; set; }

        /// <summary>
        /// Identificador da transação Pix
        /// </summary>
        public string TxId { get; set; }

        /// <summary>
        /// QRCODE do boleto híbrido
        /// </summary>
        public string CodigoQrCode { get; set; }
        
        /// <summary>
        /// Percentual de multa do boleto
        /// </summary>
        public decimal Multa { get; set; }

        /// <summary>
        /// Valor de abatimento concedido do boleto
        /// </summary>
        public decimal Abatimento { get; set; }

        /// <summary>
        /// Tipo de juros do boleto
        /// </summary>
        public string TipoJuros { get; set; }

        /// <summary>
        /// Valor/percentual de juros do boleto
        /// </summary>
        public decimal Juros { get; set; }

        /// <summary>
        /// Quantidade de dias para protesto automático do boleto
        /// </summary>
        public int DiasProtesto { get; set; }

        /// <summary>
        /// Validade após vencimento
        /// </summary>
        public int ValidadeAposVencimento { get; set; }

        /// <summary>
        /// Dias para negativação do boleto
        /// </summary>
        public int DiasNegativacao { get; set; }

        /// <summary>
        /// Tipo de desconto do boleto.
        /// <para>Podendo ser:</para>
        /// <para>A – VALOR</para>
        /// <para>B - PERCENTUAL</para>
        /// </summary>
        public string TipoDesconto { get; set; }

        /// <summary>
        /// Valor do desconto antecipado do boleto
        /// </summary>
        public decimal DescontoAntecipacao { get; set; }

        /// <summary>
        /// valores de liquidação do boleto
        /// </summary>
        public DadosLiquidacao DadosLiquidacao { get; set; }
        
        /// <summary>
        /// Descontos
        /// </summary>
        public Desconto[] Descontos { get; set; }
        
        /// <summary>
        /// Data movimento
        /// </summary>
        public string DataMovimento { get; set; }
        
        /// <summary>
        /// Data previsão pagamento
        /// </summary>
        public string DataPrevisaoPagamento { get; set; }
    }

    /// <summary>
    /// Dados do beneficiário final
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class BeneficiarioFinalSicredi
    {
        /// <summary>
        /// Código do beneficiário final
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// Documento do beneficiário final
        /// </summary>
        public string Documento { get; set; }

        /// <summary>
        /// Nome do beneficiário final
        /// </summary>
        public string Nome { get; set; }
    }

    /// <summary>
    /// Dados da liquidação
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class DadosLiquidacao
    {
        /// <summary>
        /// Data e hora da liquidação do boleto
        /// </summary>
        public DateTime Data { get; set; }
        
        /// <summary>
        /// Valor da liquidação do boleto
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Valor da multa cobrado liquidação
        /// </summary>
        public decimal Multa { get; set; }

        /// <summary>
        /// Valor do abatimento concedido na liquidação
        /// </summary>
        public decimal Abatimento { get; set; }

        /// <summary>
        /// Valor de juros cobrado na liquidação
        /// </summary>
        public decimal Juros { get; set; }

        /// <summary>
        /// Valor do desconto concedido na liquidação
        /// </summary>
        public decimal Desconto { get; set; }
    }

    /// <summary>
    /// Dados de desconto
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class Desconto
    {
        /// <summary>
        /// Número da ordem.
        /// <para>podendo ser:</para>
        /// <para>1- Desconto 1</para>
        /// <para>2- Desconto 2</para>
        /// <para>3- Desconto 3</para>
        /// </summary>
        public int NumeroOrdem { get; set; }

        /// <summary>
        /// Valor/percentual de desconto
        /// </summary>
        public int ValorDesconto { get; set; }

        /// <summary>
        /// Data limite do desconto
        /// </summary>
        public string DataLimite { get; set; }
    }

    /// <summary>
    /// Dados do pagador
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PagadorSicredi
    {
        /// <summary>
        /// Codigo do pagador
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// Documento do pagador
        /// </summary>
        public string Documento { get; set; }

        /// <summary>
        /// Nome do pagador
        /// </summary>
        public string Nome { get; set; }
    }
}