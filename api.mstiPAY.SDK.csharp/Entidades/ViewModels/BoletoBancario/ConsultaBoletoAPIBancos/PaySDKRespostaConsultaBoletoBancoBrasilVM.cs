using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario.ConsultaBoletoAPIBancos
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRespostaConsultaBoletoBancoBrasilVM
    {
        public string CodigoLinhaDigitavel { get; set; }
        public string TextoEmailPagador { get; set; }
        public string TextoMensagemBloquetoTitulo { get; set; }
        public int CodigoTipoMulta { get; set; }
        public int CodigoCanalPagamento { get; set; }
        public string NumeroContratoCobranca { get; set; }
        public int CodigoTipoInscricaoSacado { get; set; }
        public string NumeroInscricaoSacadoCobranca { get; set; }

        /// <summary> 
        /// Código da situação atual do boleto
        /// 
        /// <para>1 - NORMAL</para>
        /// <para>2 - MOVIMENTO CARTORIO</para>
        /// <para>3 - EM CARTORIO</para>
        /// <para>4 - TITULO COM OCORRENCIA DE CARTORIO</para>
        /// <para>5 - PROTESTADO ELETRONICO</para>
        /// <para>6 - LIQUIDADO</para>
        /// <para>7 - BAIXADO</para>
        /// <para>8 - TITULO COM PENDENCIA DE CARTORIO</para>
        /// <para>9 - TITULO PROTESTADO MANUAL</para>
        /// <para>10 - TITULO BAIXADO/PAGO EM CARTORIO</para>
        /// <para>11 - TITULO LIQUIDADO/PROTESTADO</para>
        /// <para>12 - TITULO LIQUID/PGCRTO</para>
        /// <para>13 - TITULO PROTESTADO AGUARDANDO BAIXA</para>
        /// <para>14 - TITULO EM LIQUIDACAO</para>
        /// <para>15 - TITULO AGENDADO BB</para>
        /// <para>16 - TITULO CREDITADO</para>
        /// <para>17 - PAGO EM CHEQUE - AGUARD.LIQUIDACAO</para>
        /// <para>18 - PAGO PARCIALMENTE</para>
        /// <para>19 - PAGO PARCIALMENTE CREDITADO</para>
        /// <para>21 - TITULO AGENDADO OUTROS BANCOS</para>
        /// </summary> 
        public int CodigoEstadoTituloCobranca { get; set; }

        public int CodigoTipoTituloCobranca { get; set; }
        public int CodigoModalidadeTitulo { get; set; }
        public string CodigoAceiteTituloCobranca { get; set; }
        public int CodigoPrefixoDependenciaCobrador { get; set; }
        public int CodigoIndicadorEconomico { get; set; }
        public string NumeroTituloCedenteCobranca { get; set; }
        public int CodigoTipoJuroMora { get; set; }
        public string DataEmissaoTituloCobranca { get; set; }
        public string DataRegistroTituloCobranca { get; set; }
        public string DataVencimentoTituloCobranca { get; set; }
        public double ValorOriginalTituloCobranca { get; set; }
        public double ValorAtualTituloCobranca { get; set; }
        public double ValorPagamentoParcialTitulo { get; set; }
        public double ValorAbatimentoTituloCobranca { get; set; }
        public double PercentualImpostoSobreOprFinanceirasTituloCobranca { get; set; }
        public double ValorImpostoSobreOprFinanceirasTituloCobranca { get; set; }
        public double ValorMoedaTituloCobranca { get; set; }
        public double PercentualJuroMoraTitulo { get; set; }
        public double ValorJuroMoraTitulo { get; set; }
        public double PercentualMultaTitulo { get; set; }
        public double ValorMultaTituloCobranca { get; set; }
        public double QuantidadeParcelaTituloCobranca { get; set; }
        public string DataBaixaAutomaticoTitulo { get; set; }
        public string TextoCampoUtilizacaoCedente { get; set; }
        public string IndicadorCobrancaPartilhadoTitulo { get; set; }
        public string NomeSacadoCobranca { get; set; }
        public string TextoEnderecoSacadoCobranca { get; set; }
        public string NomeBairroSacadoCobranca { get; set; }
        public string NomeMunicipioSacadoCobranca { get; set; }
        public string SiglaUnidadeFederacaoSacadoCobranca { get; set; }
        public int NumeroCepSacadoCobranca { get; set; }
        public double ValorMoedaAbatimentoTitulo { get; set; }
        public string DataProtestoTituloCobranca { get; set; }
        public int CodigoTipoInscricaoSacador { get; set; }
        public string NumeroInscricaoSacadorAvalista { get; set; }
        public string NomeSacadorAvalistaTitulo { get; set; }
        public double PercentualDescontoTitulo { get; set; }
        public string DataDescontoTitulo { get; set; }
        public double ValorDescontoTitulo { get; set; }
        public int CodigoDescontoTitulo { get; set; }
        public double PercentualSegundoDescontoTitulo { get; set; }
        public string DataSegundoDescontoTitulo { get; set; }
        public double ValorSegundoDescontoTitulo { get; set; }
        public int CodigoSegundoDescontoTitulo { get; set; }
        public double PercentualTerceiroDescontoTitulo { get; set; }
        public string DataTerceiroDescontoTitulo { get; set; }
        public double ValorTerceiroDescontoTitulo { get; set; }
        public int CodigoTerceiroDescontoTitulo { get; set; }
        public string DataMultaTitulo { get; set; }
        public double NumeroCarteiraCobranca { get; set; }
        public double NumeroVariacaoCarteiraCobranca { get; set; }
        public double QuantidadeDiaProtesto { get; set; }
        public double QuantidadeDiaPrazoLimiteRecebimento { get; set; }
        public string DataLimiteRecebimentoTitulo { get; set; }
        public string IndicadorPermissaoRecebimentoParcial { get; set; }
        public string TextoCodigoBarrasTituloCobranca { get; set; }
        public int CodigoOcorrenciaCartorio { get; set; }
        public double ValorImpostoSobreOprFinanceirasRecebidoTitulo { get; set; }
        public double ValorAbatimentoTotal { get; set; }
        public double ValorJuroMoraRecebido { get; set; }
        public double ValorDescontoUtilizado { get; set; }
        public double ValorPagoSacado { get; set; }
        public double ValorCreditoCedente { get; set; }
        public int CodigoTipoLiquidacao { get; set; }
        public string DataCreditoLiquidacao { get; set; }
        public string DataRecebimentoTitulo { get; set; }
        public int CodigoPrefixoDependenciaRecebedor { get; set; }
        public int CodigoNaturezaRecebimento { get; set; }
        public string NumeroIdentidadeSacadoTituloCobranca { get; set; }
        public string CodigoResponsavelAtualizacao { get; set; }
        public int CodigoTipoBaixaTitulo { get; set; }
        public double ValorMultaRecebido { get; set; }
        public double ValorReajuste { get; set; }
        public double ValorOutroRecebido { get; set; }
        public int CodigoIndicadorEconomicoUtilizadoInadimplencia { get; set; }
    }
}