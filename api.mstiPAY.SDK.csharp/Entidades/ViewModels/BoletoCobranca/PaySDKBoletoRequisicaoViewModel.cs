using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Shared;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoRequisicaoViewModel : PaySDKNotificavel
    {
        /// <summary>
        /// Ambiente da transação
        /// </summary>
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary>
        /// Banco no qual será realizada a transação
        /// </summary>
        [JsonProperty(Order = 2)]
        public EPaySDKBancoIntegrador Banco { get; set; }

        /// <summary>
        /// Data de emissão do boleto. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 3)]
        public string DataEmissao { get; set; }

        /// <summary>
        /// Data de vencimento do boleto. Formato: "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 4)]
        public string DataVencimento { get; set; }

        /// <summary> 
        /// Valor de cobrança > 000 (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// Valor do boleto no registro.
        /// Deve ser maior que a soma dos campos “VALOR DO DESCONTO DO TÍTULO” e “VALOR DO ABATIMENTO DO TÍTULO”, se informados.
        /// Informação não passível de alteração após a criação.
        /// No caso de emissão com valor equivocado, sugerimos cancelar e emitir novo boleto.
        /// </summary> 
        [JsonProperty(Order = 5)]
        public int ValorOriginal { get; set; }

        /// <summary> 
        /// Valor de dedução do boleto >= 000 (dois últimos caracteres representam os centavos) 
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary> 
        [JsonProperty(Order = 6)]
        public int ValorAbatimento { get; set; }

        /// <summary>
        /// Valor do IOF (Imposto sobre Operações Financeiras)
        /// </summary>
        [JsonProperty(Order = 7)]
        public string IOF { get; set; }

        /// <summary>
        /// Tipo do protesto do boleto.
        /// <para>BRADESCO / SICOOB / SANTANDER:</para>
        /// <para>1 - PROTESTAR DIAS CORRIDOS</para>
        /// <para>2 - PROTESTAR DIAS ÚTEIS</para>
        /// </summary>
        [JsonProperty(Order = 8)]
        public int TipoProtesto { get; set; }

        /// <summary>
        /// Quantos dias após a data de vencimento do boleto para iniciar o processo de cobrança através de protesto. (valor inteiro >= 0).
        /// <para>SICOOB / SANTANDER: Deve ser preenchido caso o campo 'TipoProtesto' seja diferente de '3'.</para>
        /// <para>SICREDI: Não poderá ser informado, caso o campo “QuantidadeDiasNegativacao” esteja preenchido (deve ter entre 3 e 99 dias)</para>
        /// </summary>
        [JsonProperty(Order = 9)]
        public int QuantidadeDiasProtesto { get; set; }

        /// <summary>
        /// Tipo da negativação do boleto.
        /// <para>SICOOB:</para>
        /// <para>2 - NEGATIVAR DIAS ÚTEIS</para>
        /// <para>3 - NÃO NEGATIVAR</para>
        /// </summary>
        [JsonProperty(Order = 10)]
        public int TipoNegativacao { get; set; }

        /// <summary>
        /// Quantos dias após a data de vencimento do boleto para iniciar o processo de negativação através da opção escolhida no campo orgaoNegativador. (valor inteiro >= 0).
        /// <para>SICOOB: Deve ser preenchido caso o campo TipoNegativacao seja igual a '2'.</para>
        /// <para>SICREDI: Não poderá ser informado, caso o campo “QuantidadeDiasProtesto” esteja preenchido (deve ter entre 3 e 99 dias)</para>
        /// </summary>
        [JsonProperty(Order = 11)]
        public int QuantidadeDiasNegativacao { get; set; }

        /// <summary> 
        /// Indicador de que o boleto pode ou não ser recebido após o vencimento. (Campo não obrigatório) 
        /// 
        /// <para>Se não informado, será assumido a informação de limite de recebimento que está definida no convênio.</para> 
        /// <para></para> 
        /// <para>Quando informado "S" em conjunto com o campo "numeroDiasLimiteRecebimento", será definido a quantidade de dias(corridos) que este boleto ficará disponível para pagamento após seu vencimento.</para> 
        /// <para>-Obs.: Se definido "S" e o campo "numeroDiasLimiteRecebimento" ficar com valor zero também será assumido a informação de limite de recebimento que está definida no convênio.</para> 
        /// <para></para> 
        /// <para>Quando informado "N", fica definindo que o boleto NÃO permite pagamento em atraso, portanto só aceitará pagamento até a data do vencimento ou o próximo dia útil, quando o vencimento ocorrer em dia não útil.</para> 
        /// <para></para> 
        /// <para>Quando informado qualquer valor diferente de "S" ou "N" será assumido a informação de limite de recebimento que está definida no convênio.</para> 
        /// </summary> 
        [JsonProperty(Order = 12)]
        public string IndicadorAceiteTituloVencido { get; set; }

        /// <summary>
        /// Número de dias limite para recebimento. Informar valor inteiro > 0.
        /// </summary>
        [JsonProperty(Order = 13)]
        public int NumeroDiasLimiteRecebimento { get; set; }

        /// <summary>
        /// Código para identificar se o boleto de cobrança foi aceito (reconhecimento da dívida pelo Pagador).
        /// Domínios: A - ACEITE N - NAO ACEITE
        /// </summary>
        [JsonProperty(Order = 14)]
        public string CodigoAceite { get; set; }

        /// <summary>
        /// Número de identificação do boleto (correspondente ao SEU NÚMERO)
        /// <para>SANTANDER: Limitado a 15 caracteres.</para>
        /// <para>SICREDI: Limitado a 10 caracteres.</para>
        /// <para>SICOOB: Limitado a 18 caracteres.</para>
        /// <para>BRADESCO: Limitado a 25 caracteres.</para>
        /// <para>BANCO DO BRASIL: Limitado a 15 caracteres - Letras Maiúsculas.</para>
        /// </summary>
        [JsonProperty(Order = 15)]
        public string NumeroTituloBeneficiario { get; set; }

        /// <summary>
        /// Informações adicionais sobre o beneficiário.
        /// </summary>
        [JsonProperty(Order = 16)]
        public string CampoUtilizacaoBeneficiario { get; set; }

        /// <summary>
        /// Mensagem definida pelo beneficiário para ser impressa no boleto. (Limitado a 30 caracteres)
        /// </summary>
        [JsonProperty(Order = 17)]
        public string MensagemBloquetoOcorrencia { get; set; }

        /// <summary>
        /// Define a ausência ou a forma como será concedido o desconto para o Título de Cobrança
        /// </summary>
        [JsonProperty(Order = 18)]
        public PaySDKDescontoPadraoShared Desconto { get; set; }

        /// <summary>
        /// Define a ausência ou a forma como será concedido o desconto para o Título de Cobrança para o segundo desconto
        /// </summary>
        [JsonProperty(Order = 19)]
        public PaySDKDescontoBaseShared SegundoDesconto { get; set; }

        /// <summary>
        /// Define a ausência ou a forma como será concedido o desconto para o Título de Cobrança para o terceiro desconto
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKDescontoBaseShared TerceiroDesconto { get; set; }

        /// <summary>
        /// Dados de juros
        /// </summary>
        [JsonProperty(Order = 21)]
        public PaySDKJurosShared JurosMora { get; set; }

        /// <summary>
        /// Dados de multa
        /// </summary>
        [JsonProperty(Order = 22)]
        public PaySDKMultaShared Multa { get; set; }

        /// <summary>
        /// Dados de bonificação
        /// </summary>
        [JsonProperty(Order = 23)]
        public PaySDKBoletoBonificacao Bonificacao { get; set; }

        /// <summary>
        /// Pagamento parcial do boleto
        /// </summary>
        [JsonProperty(Order = 24)]
        public PaySDKBoletoPagamentoParcial PagamentoParcial { get; set; }

        /// <summary>
        /// Número da fatura - Número de controle do cliente
        /// </summary>
        [JsonProperty(Order = 25)]
        public string IdFatura { get; set; }

        /// <summary>
        /// Informações do pagador do boleto
        /// </summary>
        [JsonProperty(Order = 26)]
        public PaySDKPagadorSharedVM Pagador { get; set; }
        
        /// <summary>
        /// Informações do sacador/avalista do boleto
        /// </summary>
        [JsonProperty(Order = 27)]
        public PaySDKPagadorSharedVM SacadorAvalista { get; set; }

        /// <summary>
        /// Informações do beneficiário. Quem receberá o valor da cobrança
        /// </summary>
        [JsonProperty(Order = 28)]
        public PaySDKBoletoBeneficiarioFinal BeneficiarioFinal { get; set; }

        /// <summary> 
        /// Código para informar se o boleto terá um QRCode Pix atrelado. Se informado caracter inválido, assumirá 'N'. 
        /// <para>'S' - QRCODE DINAMICO</para> 
        /// <para>'N' - SEM Pix; OUTRO - SEM Pix</para> 
        /// </summary> 
        [JsonProperty(Order = 29)]
        public string IndicadorPix { get; set; }

        /// <summary>
        /// Prazo para baixa automática da cobrança
        /// <para>No Bradesco para uso do campo Decurso de prazo “tipoPrazoDecursoTres” na requisição, o indicador no contrato de cobrança precisa estar cadastrado como ZERO.</para>
        /// </summary>
        [JsonProperty(Order = 30)]
        public string PrazoDecurso { get; set; }

        public PaySDKBoletoRequisicaoViewModel() { }

        [ComVisible(false)]
        public override void ExecutaValidacoes() { }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoBonificacao
    {
        /// <summary>
        /// Data Limite para Bonificação (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 1)]
        public string Data { get; set; }

        /// <summary>
        /// Para o Bradesco, caso não informado assumirá o valor: 2 – dias úteis
        /// </summary>
        [JsonProperty(Order = 2)]
        public int Prazo { get; set; }

        /// <summary>
        /// Porcentagem da Bonificação, não deve ser preechido se "Valor" também for preechido
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Valor da Bonificação, não deve ser preechido se "Porcentagem" também for preechida
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Valor { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoPagamentoParcial
    {
        /// <summary> 
        /// BANCOBRASIL / BRADESCO / SANTANDER: Código para identificação da autorização de pagamento parcial do boleto. 
        /// <para>S - SIM</para> 
        /// <para>N - NÃO</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public string IndicadorPagamentoParcial { get; set; }

        /// <summary>
        /// <para>BRADESCO / SANTANDER: Quantidade de pagamentos parciais a ser atribuída ao boleto.</para>
        /// <para>Sendo o máximo de 99.</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public int QuantidadePagamentosParciais { get; set; }

        /// <summary>
        /// <para>SANTANDER: Tipo de valor a ser definido para mínimo e máximo para pagamento parcial</para>
        /// <para>1 - VALOR</para>
        /// <para>2 - PERCENTUAL</para>
        /// </summary>
        [JsonProperty(Order = 3)]
        public int TipoPagamentoParcial { get; set; }

        /// <summary>
        /// <para>SANTANDER: Valor ou percentual mínimo para pagamento parcial do boleto</para>
        /// </summary>
        [JsonProperty(Order = 4)]
        public string MinimoPagamentoParcial { get; set; }

        /// <summary>
        /// <para>SANTANDER: Valor ou percentual máximo para pagamento parcial do boleto</para>
        /// </summary>
        [JsonProperty(Order = 5)]
        public string MaximoPagamentoParcialBoleto { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKBoletoBeneficiarioFinal
    {
        /// <summary> 
        /// Código que identifica o tipo de inscrição do beneficiário final. 
        /// Domínios: 
        /// <para>1 - CPF</para> 
        /// <para>2 - CNPJ</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public string TipoInscricao { get; set; }

        /// <summary>
        /// Número de registro do beneficiário final. 
        /// <para>Para o tipo = 1, informar numero do CPF.</para>
        /// <para>Para o tipo = 2, informar numero do CNPJ.</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public string NumeroInscricao { get; set; }

        /// <summary>
        /// Nome do beneficiário final
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Nome { get; set; }
    }
}