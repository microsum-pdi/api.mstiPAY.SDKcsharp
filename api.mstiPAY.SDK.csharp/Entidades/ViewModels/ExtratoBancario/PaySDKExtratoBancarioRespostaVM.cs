using api.mstiPAY.SDKcsharp.Entidades.Enums;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKExtratoBancarioRespostaVM
    {
        /// <summary>
        /// Número identificador da transação.
        /// </summary>
        public string NumeroDocumento { get; set; }

        /// <summary>
        /// Data em que foi realizada a transação (formato "yyyy-MM-dd").
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// Data de lançamento da transação (formato "yyyy-MM-dd").
        /// </summary>
        public string DataLote { get; set; }

        /// <summary>
        /// Indicador para informar o sinal do valor armazenado no campo "valorLancamento".
        /// </summary>
        public EPaySDKTipoOperacaoFinanceira TipoOperacao { get; set; }

        /// <summary>
        /// Valor monetário do lançamento expresso em Reais (BRL), com duas casas decimais.
        /// (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        public decimal ValorLancamento { get; set; }

        /// <summary>
        /// Descrição da forma de transação utilizada
        /// <para></para> 
        /// Informações como: "textoDescricaoHistorico", "descritivoLancamentoAbreviado", "descricao", "transactionName", etc
        /// </summary>
        public string Descricao { get; set; }

        /// <summary>
        /// Texto com informações complementares acerca do lançamento.
        /// <para></para> 
        /// Informações como: "textoInformacaoComplementar", "segundaLinhalLancamento", "descritivoLancamentoCompleto", "descInfComplementar", "historicComplement", etc
        /// </summary>
        public string DescricaoComplementar { get; set; }
    }
}
