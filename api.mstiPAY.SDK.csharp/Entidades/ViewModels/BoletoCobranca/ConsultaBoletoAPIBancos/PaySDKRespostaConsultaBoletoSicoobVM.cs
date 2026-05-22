using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca.ConsultaBoletoAPIBancos
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRespostaConsultaBoletoSicoobVM
    {
        /// <summary>
        /// Número que identifica o contrato do beneficiário.
        /// </summary>
        public int NumeroCliente { get; set; }

        /// <summary>
        /// Número que identifica a modalidade do boleto.
        /// <para>1 - SIMPLES COM REGISTRO</para>
        /// <para>3 - CAUCIONADA</para>
        /// <para>4 - VINCULADA</para>
        /// <para>5 - CARNÊ DE PAGAMENTOS</para>
        /// <para>6 - INDEXADA</para>
        /// <para>8 - COBRANÇA CONTA CAPITAL</para>
        /// </summary>
        public int CodigoModalidade { get; set; }

        /// <summary>
        /// Número da Conta Corrente para crédito do boleto.
        /// </summary>
        public string NumeroContaCorrente { get; set; }

        /// <summary>
        /// Espécie do documento
        /// <para>CH - Cheque</para>
        /// <para>DM - Duplicata Mercantil</para>
        /// <para>DMI - Duplicata Mercantil Indicação</para>
        /// <para>DS - Duplicata de Serviço</para>
        /// <para>DSI - Duplicata Serviço Indicação</para>
        /// <para>DR - Duplicata Rural</para>
        /// <para>LC - Letra de Câmbio</para>
        /// <para>NCC - Nota de Crédito Comercial</para>
        /// <para>NCE - Nota de Crédito Exportação</para>
        /// <para>NCI - Nota de Crédito Industrial</para>
        /// <para>NCR - Nota de Crédito Rural</para>
        /// <para>NP - Nota Promissória</para>
        /// <para>NPR - Nota Promissória Rural</para>
        /// <para>TM - Triplicata Mercantil</para>
        /// <para>TS - Triplicata de Serviço</para>
        /// <para>NS - Nota de Seguro</para>
        /// <para>RC - Recibo</para>
        /// <para>FAT - Fatura</para>
        /// <para>ND - Nota de Débito</para>
        /// <para>AP - Apólice de Seguro</para>
        /// <para>ME - Mensalidade Escolar</para>
        /// <para>PC - Pagamento de Consórcio</para>
        /// <para>NF - Nota Fiscal</para>
        /// <para>DD - Documento de Dívida</para>
        /// <para>CC - Cartão de Crédito</para>
        /// <para>BDP - Boleto Proposta</para>
        /// <para>OU - Outros</para>
        /// </summary>
        public string CodigoEspecieDocumento { get; set; }

        /// <summary>
        /// Data de emissão do boleto
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataEmissao { get; set; }

        /// <summary>
        /// Número que identifica o boleto.
        /// </summary>
        public int NossoNumero { get; set; }

        /// <summary>
        /// Informar o número que identifica o boleto no sistema do beneficiário. Tamanho máximo 18
        /// </summary>
        public string SeuNumero { get; set; }

        /// <summary>
        /// Destinado para uso da Empresa Cedente para identificação do Boleto
        /// </summary>
        public string IdentificacaoBoletoEmpresa { get; set; }

        /// <summary>
        /// Número de código de barras do boleto com 44 posições.
        /// </summary>
        public string CodigoBarras { get; set; }

        /// <summary>
        /// Número da linha digitável do boleto com 47 posições.
        /// </summary>
        public string LinhaDigitavel { get; set; }

        /// <summary>
        /// Identificação de Emissão do Boleto
        /// <para>1 - Banco Emite</para>
        /// <para>2 - Cliente Emite</para>
        /// </summary>
        public int IdentificacaoEmissaoBoleto { get; set; }

        /// <summary>
        /// Identificação de Distribuição do Boleto
        /// <para>1 Banco Distribui</para>
        /// <para>2 Cliente Distribui</para>
        /// </summary>
        public int IdentificacaoDistribuicaoBoleto { get; set; }

        /// <summary>
        /// Valor nominal do boleto.
        /// </summary>
        public string Valor { get; set; }

        /// <summary>
        /// Data de vencimento do boleto.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataVencimento { get; set; }

        /// <summary>
        /// Data de limite para pagamento do boleto.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataLimitePagamento { get; set; }

        /// <summary>
        /// Valor do abatimento.
        /// </summary>
        public string ValorAbatimento { get; set; }

        /// <summary>
        /// Informar o tipo de desconto atribuido ao boleto.
        /// <para>0 - Sem Desconto</para>
        /// <para>1 - Valor Fixo Até a Data Informada</para>
        /// <para>2 - Percentual até a data informada</para>
        /// <para>3 - Valor por antecipação dia corrido</para>
        /// <para>4 - Valor por antecipação dia útil</para>
        /// <para>5 - Percentual por antecipação dia corrido</para>
        /// <para>6 - Percentual por antecipação dia útil</para>
        /// </summary>
        public string TipoDesconto { get; set; }

        /// <summary>
        /// Data do primeiro desconto.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataPrimeiroDesconto { get; set; }

        /// <summary>
        /// Valor do primeiro desconto
        /// </summary>
        public string ValorPrimeiroDesconto { get; set; }

        /// <summary>
        /// Data do segundo desconto
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataSegundoDesconto { get; set; }

        /// <summary>
        /// Valor do segundo desconto
        /// </summary>
        public string ValorSegundoDesconto { get; set; }

        /// <summary>
        /// Data do terceiro desconto
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataTerceiroDesconto { get; set; }

        /// <summary>
        /// Valor do terceiro desconto
        /// </summary>
        public string ValorTerceiroDesconto { get; set; }

        /// <summary>
        /// Tipo de Multa
        /// <para>0 - Isento</para>
        /// <para>1 - Valor Fixo</para>
        /// <para>2 - Percentual</para>
        /// </summary>
        public int TipoMulta { get; set; }

        /// <summary>
        /// Deve ser maior que a data de vencimento do boleto e menor ou igual que data limite de pagamento.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataMulta { get; set; }

        /// <summary>
        /// Valor da multa.
        /// </summary>
        public string ValorMulta { get; set; }

        /// <summary>
        /// Tipo de Juros de Mora
        /// <para>1 Valor por dia</para>
        /// <para>2 Taxa Mensal</para>
        /// <para>3 Isento</para>
        /// </summary>
        public int TipoJurosMora { get; set; }

        /// <summary>
        /// Deve ser maior que a data de vencimento do boleto e menor ou igual que data limite de pagamento. 
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataJurosMora { get; set; }

        /// <summary>
        /// Valor do Juros de Mora.
        /// </summary>
        public string ValorJurosMora { get; set; }

        /// <summary>
        /// Número da parcela.
        /// </summary>
        public string NumeroParcela { get; set; }

        /// <summary>
        /// Identificador do aceite do boleto.
        /// </summary>
        public bool Aceite { get; set; }

        /// <summary>
        /// Código de Negativação do Boleto
        /// <para>2 - Negativar Dias Úteis</para>
        /// <para>3 - Não Negativar</para>
        /// </summary>
        public int CodigoNegativacao { get; set; }

        /// <summary>
        /// Número de Dias para Negativação do Boleto
        /// </summary>
        public int NumeroDiasNegativacao { get; set; }

        /// <summary>
        /// Código de Protesto do Boleto
        /// <para>1 Protestar Dias Corridos</para>
        /// <para>2 Protestar Dias Úteis</para>
        /// <para>3 Não Protestar</para>
        /// </summary>
        public int CodigoProtesto { get; set; }

        /// <summary>
        /// Número de Dias para Protesto do Boleto
        /// </summary>
        public int NumeroDiasProtesto { get; set; }

        /// <summary>
        /// Quantidade de Dias de Float.
        /// </summary>
        public int QuantidadeDiasFloat { get; set; }

        /// <summary>
        /// Dados do pagador
        /// </summary>
        public PagadorSicoob Pagador { get; set; }

        /// <summary>
        /// Dados do beneficiário
        /// </summary>
        public BeneficiarioFinal BeneficiarioFinal { get; set; }

        /// <summary>
        /// Lista de instruções ao pagador
        /// </summary>
        public string[] MensagensInstrucao { get; set; }

        /// <summary>
        /// Lista de histórico do boleto
        /// </summary>
        public HistoricoBoleto[] ListaHistorico { get; set; }

        /// <summary>
        /// Descreve a Situação atual do Boleto
        /// <para>0 - Em Aberto</para>
        /// <para>1 - Baixado</para>
        /// <para>2 - Liquidado</para>
        /// </summary>
        [BsonRepresentation(BsonType.String)]
        public ESituacaoBoletoSicoob SituacaoBoleto { get; set; }

        /// <summary>
        /// Rateio do boleto
        /// </summary>
        public RateioCredito[] RateioCreditos { get; set; }

        /// <summary>
        /// QRCode para pagamento com Pix
        /// </summary>
        public string QrCode { get; set; }

        /// <summary>
        /// Indicar o id do contatroCobranca
        /// </summary>
        public string NumeroContratoCobranca { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PagadorSicoob
    {
        /// <summary>
        /// CPF ou CNPJ do pagador. Tamanho máximo 14
        /// </summary>
        public string NumeroCpfCnpj { get; set; }

        /// <summary>
        /// Nome completo do pagador. Tamanho máximo 50
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Endereço do pagador.
        /// </summary>
        public string Endereco { get; set; }

        /// <summary>
        /// Bairro do pagador.
        /// </summary>
        public string Bairro { get; set; }

        /// <summary>
        /// Cidade do pagador.
        /// </summary>
        public string Cidade { get; set; }

        /// <summary>
        /// CEP do pagador.
        /// </summary>
        public string Cep { get; set; }

        /// <summary>
        /// UF do pagador.
        /// </summary>
        public string Uf { get; set; }

        /// <summary>
        /// E-mail do Pagador.
        /// </summary>
        public string Email { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class BeneficiarioFinal
    {
        /// <summary>
        /// CPF ou CNPJ do Beneficário Final. Antigo Sacador Avalista. Tamanho máximo 14
        /// </summary>
        public string NumeroCpfCnpj { get; set; }

        /// <summary>
        /// Nome do Beneficário Final. Antigo Sacador Avalista. Tamanho máximo 50
        /// </summary>
        public string Nome { get; set; }
    }

    public class HistoricoBoleto
    {
        /// <summary>
        /// Data do Hitórico.
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataHistorico { get; set; }

        /// <summary>
        /// Tipo do Histórico.
        /// <para>1 - ENTRADA</para>
        /// <para>2 - ALTERAÇÃO</para>
        /// <para>3 - PRORROGAÇÃO</para>
        /// <para>4 - TARIFAS</para>
        /// <para>5 - PROTESTO</para>
        /// <para>6 - LIQUIDAÇÃO ou BAIXA.</para>
        /// </summary>
        public int TipoHistorico { get; set; }

        /// <summary>
        /// Descrição do Histórico.
        /// </summary>
        public string DescricaoHistorico { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    [ComVisible(true)]
    public enum ESituacaoBoletoSicoob
    {
        /// <summary>
        /// Em Aberto
        /// </summary>
        [EnumMember(Value = "Em Aberto")]
        Em_Aberto,

        /// <summary>
        /// Baixado
        /// </summary>
        [EnumMember(Value = "Baixado")]
        Baixado,

        /// <summary>
        /// Liquidado
        /// </summary>
        [EnumMember(Value = "Liquidado")]
        Liquidado,
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class RateioCredito
    {
        /// <summary>
        /// Número do Banco de Destino
        /// </summary>
        public int NumeroBanco { get; set; }

        /// <summary>
        /// Número da Agência de Destino
        /// </summary>
        public string NumeroAgencia { get; set; }

        /// <summary>
        /// Número da Conta Corrente Destino.
        /// </summary>
        public string NumeroContaCorrente { get; set; }

        /// <summary>
        /// Identificador de conta principal.
        /// </summary>
        public bool ContaPrincipal { get; set; }

        /// <summary>
        /// Tipo de valor do Rateio.
        /// <para>1 Percentual</para>
        /// </summary>
        public int CodigoTipoValorRateio { get; set; }

        /// <summary>
        /// Valor do rateio.
        /// </summary>
        public string ValorRateio { get; set; }

        /// <summary>
        /// Tipo de cálculo do Rateio.
        /// <para>1 Valor Cobrado</para>
        /// </summary>
        public int CodigoTipoCalculoRateio { get; set; }

        /// <summary>
        /// CPF ou CNPJ do titular da conta. Tamanho máximo 14
        /// </summary>
        public string NumeroCpfCnpjTitular { get; set; }

        /// <summary>
        /// Nome completo do titular da conta. Tamanho máximo 50
        /// </summary>
        public string NomeTitular { get; set; }

        /// <summary>
        /// Código da Finalidade TED.
        /// <para>1 Pagamento de Impostos, Tributos e Taxas</para>
        /// <para>2 Pagamento à Concessionárias de Serviço Público</para>
        /// <para>3 Pagamentos de Dividendos</para>
        /// <para>4 Pagamento de Salários</para>
        /// <para>5 Pagamento de Fornecedores</para>
        /// <para>6 Pagamento de Honorários</para>
        /// <para>7 Pagamento de Aluguéis e Taxas de Condomínio</para>
        /// <para>8 Pagamento de Duplicatas e Títulos</para>
        /// <para>9 Pagamento de Mensalidade Escolar</para>
        /// <para>10 Crédito em Conta</para>
        /// <para>...</para>
        /// <para>99999 Outros</para>
        /// <para>Para mais informações acesse https://www.bcb.gov.br/estabilidadefinanceira/comun</para>
        /// </summary>
        public int CodigoFinalidadeTed { get; set; }

        /// <summary>
        /// Tipo de conta Finalidade TED. Tamanho máximo 2
        /// <para>CC Conta Corrente</para>
        /// <para>CD Conta de Depósito</para>
        /// <para>CG Conta garantida</para>
        /// </summary>
        public string CodigoTipoContaDestinoTed { get; set; }

        /// <summary>
        /// Quantidade de dias float (não informar junto com dataFloatCredito)
        /// </summary>
        public int QuantidadeDiasFloat { get; set; }

        /// <summary>
        /// Data do float (não informar junto com quantidadeDiasFloat)
        /// <para>Formato: yyyy-MM-dd</para>
        /// </summary>
        public string DataFloatCredito { get; set; }
    }
}
