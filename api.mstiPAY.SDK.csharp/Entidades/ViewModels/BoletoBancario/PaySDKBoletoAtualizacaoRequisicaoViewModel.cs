namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoAtualizacaoRequisicaoViewModel : PaySDKBoletoRequisicaoViewModel
    {
        /// <summary> 
        /// Número unico da transação gerado pela API
        /// </summary> 
        public string IdTransacao { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar a data de vencimento. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorNovaDataVencimento { get; set; }

        /// <summary> 
        /// Indica a intenção de atribuir desconto ao boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAtribuirDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar desconto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary>       
        public string IndicadorAlterarDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar a data do desconto do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarDataDesconto { get; set; }

        /// <summary> 
        /// Indica a intenção de protestar o boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorProtestar { get; set; }

        /// <summary> 
        /// Indica a intenção de sustar/cancelar um comando de protesto do boleto que já tenha sido processado pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorSustacaoProtesto { get; set; }

        /// <summary> 
        /// Deve ser utilizada para cancelar uma instrução de protesto enviada ao Banco na mesma data ou que ainda não tenha sido processada pelo Banco. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCancelarProtesto { get; set; }

        /// <summary> 
        /// . 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorIncluirAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de incluir abatimento no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarAbatimento { get; set; }

        /// <summary> 
        /// Indica a intenção de cobrar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCobrarJuros { get; set; }

        /// <summary> 
        /// Indica a intenção de dispensar juros no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorDispensarJuros { get; set; }

        /// <summary> 
        /// Indica a intenção de cobrar multa no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorCobrarMulta { get; set; }

        /// <summary> 
        /// Indica a intenção de dispensar cobrança de multa no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorDispensarMulta { get; set; }

        /// <summary> 
        /// Indica a intenção de negativar ou cancelar negativação boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorNegativar { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar Seu Numero no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarSeuNumero { get; set; }

        /// <summary> 
        /// Indica a intenção de alterar endereço do Pagador no boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarEnderecoPagador { get; set; }

        /// <summary> 
        /// Indica a intenção de prazo de aceite de boleto vencido. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        public string IndicadorAlterarPrazoBoletoVencido { get; set; }
    }
}