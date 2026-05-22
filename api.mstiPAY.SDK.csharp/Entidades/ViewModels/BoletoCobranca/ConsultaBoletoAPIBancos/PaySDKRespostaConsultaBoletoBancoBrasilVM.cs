using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoCobranca.ConsultaBoletoAPIBancos
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRespostaConsultaBoletoBancoBrasilVM
    {
        /// <summary>
        /// Campo correpondente à linha digitável do boleto.
        /// </summary>
        public string CodigoLinhaDigitavel { get; set; }

        /// <summary>
        /// E-mail do Pagador.
        /// </summary>
        public string TextoEmailPagador { get; set; }

        /// <summary>
        /// Mensagem para ser impressa no boleto.
        /// </summary>
        public string TextoMensagemBloquetoTitulo { get; set; }

        /// <summary>
        /// Código para identificação do tipo de multa para o Título de Cobrança.
        /// <para>Domínios: </para>
        /// <para>0 - Sem multa</para>
        /// <para>1 - Valor da Multa</para>
        /// <para>2 - Percentual da Multa</para>
        /// </summary>
        public int CodigoTipoMulta { get; set; }

        /// <summary>
        /// Código para identificação da forma de pagamento e do canal onde foi pago o boleto. Composto por 3 dígitos.
        /// <para>O primeiro dígito é: 1 Espécie 2 Débito em conta 3 Cartão de crédito 4 Cheque</para>
        /// <para>Os dois últimos: 01 Agencias - Postos tradicionais 02 Terminal de Auto - atendimento 03 Internet(home / office banking) 05 Correspondente bancário 06 Central de atendimento(Call Center) 07 Arquivo Eletrônico 08 DDA 61 Pix</para>
        /// </summary>
        public int CodigoCanalPagamento { get; set; }

        /// <summary>
        /// Código adotado pelo Banco para identificar o Contrato entre este e a Empresa Cliente.
        /// </summary>
        public string NumeroContratoCobranca { get; set; }

        /// <summary>
        /// Código que identifica o tipo de inscrição da Empresa ou Pessoa Física perante uma Instituição governamental.
        /// <para>Domínios:</para>
        /// <para>1 - CPF</para>
        /// <para>2 - CNPJ</para>
        /// </summary>
        public int CodigoTipoInscricaoSacado { get; set; }

        /// <summary>
        /// Número do CPF ou CNPJ do pagador registrado no boleto. O campo "codigoTipoInscricaoSacado" indica qual o tipo de número do documento.
        /// </summary>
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

        /// <summary>
        /// Código para identificar o tipo de boleto de cobrança
        /// 
        /// <para>1 - CHEQUE </para>
        /// <para>2 - DUPLICATA MERCANTIL </para>
        /// <para>3 - DUPLICATA MTIL POR INDICACAO </para>
        /// <para>4 - DUPLICATA DE SERVICO </para>
        /// <para>5 - DUPLICATA DE SRVC P/INDICACAO </para>
        /// <para>6 - DUPLICATA RURAL </para>
        /// <para>7 - LETRA DE CAMBIO </para>
        /// <para>8 - NOTA DE CREDITO COMERCIAL </para>
        /// <para>9 - NOTA DE CREDITO A EXPORTACAO </para>
        /// <para>10 - NOTA DE CREDITO INDULTRIAL </para>
        /// <para>11 - NOTA DE CREDITO RURAL </para>
        /// <para>12 - NOTA PROMISSORIA </para>
        /// <para>13 - NOTA PROMISSORIA RURAL </para>
        /// <para>14 - TRIPLICATA MERCANTIL </para>
        /// <para>15 - TRIPLICATA DE SERVICO </para>
        /// <para>16 - NOTA DE SEGURO </para>
        /// <para>17 - RECIBO </para>
        /// <para>18 - FATURA </para>
        /// <para>19 - NOTA DE DEBITO </para>
        /// <para>20 - APOLICE DE SEGURO </para>
        /// <para>21 - MENSALIDADE ESCOLAR </para>
        /// <para>22 - PARCELA DE CONSORCIO </para>
        /// <para>23 - DIVIDA ATIVA DA UNIAO </para>
        /// <para>24 - DIVIDA ATIVA DE ESTADO </para>
        /// <para>25 - DIVIDA ATIVA DE MUNICIPIO </para>
        /// <para>31 - CARTAO DE CREDITO </para>
        /// <para>32 - BOLETO PROPOSTA </para>
        /// <para>99 - OUTROS</para>
        /// </summary>
        public int CodigoTipoTituloCobranca { get; set; }

        /// <summary>
        /// Código para identificar a característica dos boletos dentro das modalidades de cobrança existentes no BB.
        /// 
        /// <para>1 - SIMPLES COM REGISTRO</para>
        /// <para>2 - SIMPLES SEM REGISTRO</para>
        /// <para>4 - VINCULADA</para>
        /// <para>6 - DESCONTADA</para>
        /// <para>8 - FINANCIADA VENDOR</para>
        /// </summary>
        public int CodigoModalidadeTitulo { get; set; }

        /// <summary>
        /// Código para identificar se o boleto de cobrança foi aceito (reconhecimento da dívida pelo Pagador).
        /// <para>A - ACEITE </para>
        /// <para>N -NAO ACEITE</para>
        /// </summary>
        public string CodigoAceiteTituloCobranca { get; set; }

        /// <summary>
        /// Código agência da praça do pagador (endereço).
        /// </summary>
        public int CodigoPrefixoDependenciaCobrador { get; set; }

        /// <summary>
        /// Código para identificar a moeda referenciada no boleto.
        /// 
        /// <para>0 - NENHUM </para>
        /// <para>1 - FAJTR </para>
        /// <para>2 - DOLAR </para>
        /// <para>3 - EURO </para>
        /// <para>4 - IENE </para>
        /// <para>5 - MARCO ALEMAO </para>
        /// <para>6 - FTR </para>
        /// <para>7 - IDTR </para>
        /// <para>8 - UFIR </para>
        /// <para>9 - REAL </para>
        /// <para>10 - SELIC </para>
        /// <para>11 - IGP-M </para>
        /// <para>12 - INPC </para>
        /// <para>13 - TR(BESC)</para>
        /// </summary>
        public int CodigoIndicadorEconomico { get; set; }

        /// <summary>
        /// Campo destinado para uso da Empresa Beneficiário para identificação do boleto. Equivalente ao SEU NÚMERO ou ao numeroTituloBeneficiario do request do registro
        /// </summary>
        public string NumeroTituloCedenteCobranca { get; set; }

        /// <summary>
        /// Código utilizado pela FEBRABAN para identificar o tipo de taxa de juros.
        /// 
        /// <para>0 - DISPENSAR </para>
        /// <para>1 - VALOR DIA ATRASO </para>
        /// <para>2 - TAXA MENSAL </para>
        /// <para>3 - ISENTO</para>
        /// </summary>
        public int CodigoTipoJuroMora { get; set; }

        /// <summary>
        /// Data de emissão do boleto.
        /// </summary>
        public string DataEmissaoTituloCobranca { get; set; }

        /// <summary>
        /// Data de registro do boleto.
        /// </summary>
        public string DataRegistroTituloCobranca { get; set; }

        /// <summary>
        /// Data de vencimento do boleto.
        /// </summary>
        public string DataVencimentoTituloCobranca { get; set; }

        /// <summary>
        /// Valor original do boleto indicado quando do registro.
        /// </summary>
        public double ValorOriginalTituloCobranca { get; set; }

        /// <summary>
        /// Valor atualizado do boleto, considerando possíveis abatimento e pagamento parcial, que incidem sob o valor original
        /// </summary>
        public double ValorAtualTituloCobranca { get; set; }

        /// <summary>
        /// Valores já recebidos em pagamentos parciais.
        /// </summary>
        public double ValorPagamentoParcialTitulo { get; set; }

        /// <summary>
        /// Valor do abatimento (redução do valor do documento, devido a algum problema), expresso em moeda corrente.
        /// </summary>
        public double ValorAbatimentoTituloCobranca { get; set; }

        /// <summary>
        /// Percentual do IOF - Imposto sobre Operações Financeiras - de um boleto prêmio de seguro na sua data de emissão, expresso de acordo com o tipo de moeda.
        /// </summary>
        public double PercentualImpostoSobreOprFinanceirasTituloCobranca { get; set; }

        /// <summary>
        /// Valor do IOF - Imposto sobre Operações Financeiras - de um boleto prêmio de seguro na sua data de emissão, expresso de acordo com o tipo de moeda.
        /// </summary>
        public double ValorImpostoSobreOprFinanceirasTituloCobranca { get; set; }

        /// <summary>
        /// Valor do boleto expresso em moeda variável.
        /// </summary>
        public double ValorMoedaTituloCobranca { get; set; }

        /// <summary>
        /// Porcentagem sobre o valor do boleto a ser cobrada de juros de mora.
        /// </summary>
        public double PercentualJuroMoraTitulo { get; set; }

        /// <summary>
        /// Valor sobre o valor do boleto a ser cobrado de juros de mora.
        /// </summary>
        public double ValorJuroMoraTitulo { get; set; }

        /// <summary>
        /// Porcentagem sobre o valor do boleto a ser cobrada de multa.
        /// </summary>
        public double PercentualMultaTitulo { get; set; }

        /// <summary>
        /// Valor sobre o valor do boleto a ser cobrado de multa.
        /// </summary>
        public double ValorMultaTituloCobranca { get; set; }

        /// <summary>
        /// Quantidade de parcela do boleto.
        /// </summary>
        public double QuantidadeParcelaTituloCobranca { get; set; }

        /// <summary>
        /// Data da baixa automática do boleto, conforme cadastrado no convênio.
        /// </summary>
        public string DataBaixaAutomaticoTitulo { get; set; }

        /// <summary>
        /// Texto de observações destinado ao envio de mensagens livres, a serem impressas no campo de instruções da ficha de compensação do Boleto de Pagamento.
        /// </summary>
        public string TextoCampoUtilizacaoCedente { get; set; }

        /// <summary>
        /// Código para identificação de Rateio de Crédito (partilhamento).
        /// 
        /// <para>S - SIM</para>
        /// <para>N - NÃO</para>
        /// </summary>
        public string IndicadorCobrancaPartilhadoTitulo { get; set; }

        /// <summary>
        /// Nome que identifica a pessoa, física ou jurídica, a qual se quer fazer referência.
        /// </summary>
        public string NomeSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente a localização da rua/avenida, número, complemento para entrega de correspondência.
        /// </summary>
        public string TextoEnderecoSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente ao bairro para entrega de correspondência.
        /// </summary>
        public string NomeBairroSacadoCobranca { get; set; }

        /// <summary>
        /// Texto referente ao nome do município componente do endereço utilizado para entrega de correspondência.
        /// </summary>
        public string NomeMunicipioSacadoCobranca { get; set; }

        /// <summary>
        /// Código do estado, unidade da federação componente do endereço utilizado para entrega de correspondência.
        /// </summary>
        public string SiglaUnidadeFederacaoSacadoCobranca { get; set; }

        /// <summary>
        /// Código adotado pelos Correios, para identificação de logradouros.
        /// </summary>
        public int NumeroCepSacadoCobranca { get; set; }

        /// <summary>
        /// Valor da moeda do abatimento.
        /// </summary>
        public double ValorMoedaAbatimentoTitulo { get; set; }

        /// <summary>
        /// Data para inicialização do processo de cobrança via protesto.
        /// </summary>
        public string DataProtestoTituloCobranca { get; set; }

        /// <summary>
        /// Código que identifica o tipo de inscrição do Beneficiário original do boleto de cobrança.
        /// 
        /// <para>1 - CPF</para>
        /// <para>2 - CNPJ</para>
        /// </summary>
        public int CodigoTipoInscricaoSacador { get; set; }

        /// <summary>
        /// Número do CPF ou CNPJ do Beneficiário original do boleto de cobrança.
        /// </summary>
        public string NumeroInscricaoSacadorAvalista { get; set; }

        /// <summary>
        /// Nome que identifica a entidade, pessoa física ou jurídica, Beneficiário original do boleto de cobrança.
        /// </summary>
        public string NomeSacadorAvalistaTitulo { get; set; }

        /// <summary>
        /// Percentual de desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double PercentualDescontoTitulo { get; set; }

        /// <summary>
        /// Data limite do desconto do boleto de cobrança.
        /// </summary>
        public string DataDescontoTitulo { get; set; }

        /// <summary>
        /// Valor de desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double ValorDescontoTitulo { get; set; }

        /// <summary>
        /// Código para identificação do tipo de desconto que deverá ser concedido.
        /// <para>0 - SEM DESCONTO</para>
        /// <para>1 - VLR FIXO ATE A DATA INFORMADA</para>
        /// <para>2 - PERCENTUAL ATE A DATA INFORMADA</para>
        /// <para>3 - DESCONTO POR DIA DE ANTECIPACAO</para>
        /// </summary>
        public int CodigoDescontoTitulo { get; set; }

        /// <summary>
        /// Percentual do segundo desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double PercentualSegundoDescontoTitulo { get; set; }

        /// <summary>
        /// Data limite do segundo desconto do boleto de cobrança.
        /// </summary>
        public string DataSegundoDescontoTitulo { get; set; }

        /// <summary>
        /// Valor do segundo desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double ValorSegundoDescontoTitulo { get; set; }

        /// <summary>
        /// Código para identificação do tipo do segundo desconto que deverá ser concedido.
        /// <para>0 - SEM DESCONTO</para>
        /// <para>1 - VLR FIXO ATE A DATA INFORMADA</para>
        /// <para>2 - PERCENTUAL ATE A DATA INFORMADA</para>
        /// <para>3 - DESCONTO POR DIA DE ANTECIPACAO</para>
        /// </summary>
        public int CodigoSegundoDescontoTitulo { get; set; }

        /// <summary>
        /// Percentual do terceiro desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double PercentualTerceiroDescontoTitulo { get; set; }

        /// <summary>
        /// Data limite do terceiro desconto do boleto de cobrança.
        /// </summary>
        public string DataTerceiroDescontoTitulo { get; set; }

        /// <summary>
        /// Valor do terceiro desconto a ser concedido sobre o boleto de cobrança.
        /// </summary>
        public double ValorTerceiroDescontoTitulo { get; set; }

        /// <summary>
        /// Código para identificação do tipo do terceiro desconto que deverá ser concedido.
        /// <para>0 - SEM DESCONTO</para>
        /// <para>1 - VLR FIXO ATE A DATA INFORMADA</para>
        /// <para>2 - PERCENTUAL ATE A DATA INFORMADA</para>
        /// <para>3 - DESCONTO POR DIA DE ANTECIPACAO</para>
        /// </summary>
        public int CodigoTerceiroDescontoTitulo { get; set; }

        /// <summary>
        /// Data para início da cobrança da multa.
        /// </summary>
        public string DataMultaTitulo { get; set; }

        /// <summary>
        /// Número da carteira do convênio de cobrança.
        /// </summary>
        public double NumeroCarteiraCobranca { get; set; }

        /// <summary>
        /// Número da variação da carteira do convênio de cobrança.
        /// </summary>
        public double NumeroVariacaoCarteiraCobranca { get; set; }

        /// <summary>
        /// Número de dias decorrentes após a data de vencimento para inicialização do processo de cobrança via protesto.
        /// </summary>
        public double QuantidadeDiaProtesto { get; set; }

        /// <summary>
        /// Número de dias corridos para recebimento do boleto após a data de vencimento.
        /// </summary>
        public double QuantidadeDiaPrazoLimiteRecebimento { get; set; }

        /// <summary>
        /// Data limite para recebimento do boleto após a data de vencimento.
        /// </summary>
        public string DataLimiteRecebimentoTitulo { get; set; }

        /// <summary>
        /// Código para identificação da autorização de pagamento parcial do boleto.
        /// 
        /// <para>S - SIM</para> 
        /// <para>N - NAO</para>
        /// </summary>
        public string IndicadorPermissaoRecebimentoParcial { get; set; }

        /// <summary>
        /// Código de barras do boleto.
        /// </summary>
        public string TextoCodigoBarrasTituloCobranca { get; set; }

        /// <summary>
        /// Código para identificação das ocorrências de retorno do cartório.
        /// 
        /// <para>0 - TITULO PROTOCOLADO -ANTIGO "TEC" </para>
        /// <para>1 - TITULO PAGO EM CARTORIO </para>
        /// <para>2 - TITULO PROTESTADO - ANTIGO "DDP" </para>
        /// <para>3 - TITULO RETIRADO CARTORIO - ANT.DDS </para>
        /// <para>4 - TITULO SUSTADO JUDICIALMENTE </para>
        /// <para>5 - TITULO RECUSADO SEM CUSTAS </para>
        /// <para>6 - TITULO RECUSADO COM CUSTAS </para>
        /// <para>7 - TITULO PAGO LIQUIDACAO CONDICIONAL </para>
        /// <para>8 - TITULO ACEITO </para>
        /// <para>9 - CUSTAS DE EDITAL </para>
        /// <para>20 - LQ.CARTORIO AG.SEMI-AUTOM. </para>
        /// <para>21 - CHQ DEVOLV. TIT.ENC.PROT. </para>
        /// <para>22 - TITULO SUSTADO DEFINITIVO </para>
        /// <para>23 - RETIRADA APÓS SUSTAÇÃO JUDICIAL </para>
        /// <para>59 - PAGTO CONDICIONAL VIA SELTEC </para>
        /// <para>60 - TITULO PAGO EM CARTORIO-SELTEC</para>
        /// </summary>
        public int CodigoOcorrenciaCartorio { get; set; }

        /// <summary>
        /// Valor do IOF recebido.
        /// </summary>
        public double ValorImpostoSobreOprFinanceirasRecebidoTitulo { get; set; }

        /// <summary>
        /// Valor do abatimento concedido.
        /// </summary>
        public double ValorAbatimentoTotal { get; set; }

        /// <summary>
        /// Valor dos juros recebidos.
        /// </summary>
        public double ValorJuroMoraRecebido { get; set; }

        /// <summary>
        /// Valor de desconto utilizado pelo pagador.
        /// </summary>
        public double ValorDescontoUtilizado { get; set; }

        /// <summary>
        /// Valor pago.
        /// </summary>
        public double ValorPagoSacado { get; set; }

        /// <summary>
        /// Valor líquido creditado ao beneficiário.
        /// </summary>
        public double ValorCreditoCedente { get; set; }

        /// <summary>
        /// Código para identificação do tipo de liquidação.
        /// 
        /// <para>1 CAIXA </para>
        /// <para>2 VIA COMPE </para>
        /// <para>3 EM CARTORIO </para>
        /// <para>4 PIX </para>
        /// <para>5 TITULO EM LIQUIDACAO - ORIGEM AGE </para>
        /// <para>6 TITULO EM LIQUIDACAO - PGT </para>
        /// <para>7 BANCO POSTAL </para>
        /// <para>8 TITULO LIQUIDADO VIA COMPE/STR</para>
        /// </summary>
        public int CodigoTipoLiquidacao { get; set; }

        /// <summary>
        /// Data a qual será creditado o valor inerente ao título (este campo só será preenchido após a liquidação, ou seja, após codigoEstadoTituloCobranca = 6).
        /// </summary>
        public string DataCreditoLiquidacao { get; set; }

        /// <summary>
        /// Data para a qual foi agendado o recebimento/pagamento do título.
        /// </summary>
        public string DataRecebimentoTitulo { get; set; }

        /// <summary>
        /// Código agência da praça do recebimento do boleto.
        /// </summary>
        public int CodigoPrefixoDependenciaRecebedor { get; set; }

        /// <summary>
        /// Código para identificar as ocorrências (rejeições, tarifas, custas, liquidação e baixas) do boleto.
        /// 
        /// <para>1 - NORMAL </para>
        /// <para>2 - POR CONTA </para>
        /// <para>3 - POR SALDO </para>
        /// <para>4 - CHEQUE A COMPENSAR </para>
        /// <para>7 - LIQUIDADO NA APRESENTACAO </para>
        /// <para>8 - POR CONTA EM CARTORIO </para>
        /// <para>9 - EM CARTORIO</para>
        /// </summary>
        public int CodigoNaturezaRecebimento { get; set; }

        /// <summary>
        /// Número de identidade do sacado do título.
        /// </summary>
        public string NumeroIdentidadeSacadoTituloCobranca { get; set; }

        /// <summary>
        /// Código para identificação do sistema/usuário responsável pela atualização do boleto.
        /// </summary>
        public string CodigoResponsavelAtualizacao { get; set; }

        /// <summary>
        /// Código para identificação do tipo de baixa do boleto.
        /// 
        /// <para>1 - BAIXADO POR SOLICITACAO </para>
        /// <para>2 - ENTREGA FRANCO PAGAMENTO </para>
        /// <para>9 - COMANDADA BANCO </para>
        /// <para>10 - COMANDADA CLIENTE - ARQUIVO </para>
        /// <para>11 - COMANDADA CLIENTE -ON - LINE </para>
        /// <para>12 - DECURSO PRAZO -CLIENTE </para>
        /// <para>13 - DECURSO PRAZO -BANCO </para>
        /// <para>15 - PROTESTADO </para>
        /// <para>31 - LIQUIDADO ANTERIORMENTE </para>
        /// <para>32 - HABILITADO EM PROCESSO </para>
        /// <para>35 - TRANSFERIDO PARA PERDAS </para>
        /// <para>51 - REGISTRADO INDEVIDAMENTE </para>
        /// <para>90 - BAIXA AUTOMATICA</para>
        /// </summary>
        public int CodigoTipoBaixaTitulo { get; set; }

        /// <summary>
        /// Valor de multa recebido.
        /// </summary>
        public double ValorMultaRecebido { get; set; }

        /// <summary>
        /// Valor do reajuste (índice econômico).
        /// </summary>
        public double ValorReajuste { get; set; }

        /// <summary>
        /// Outros valores recebidos.
        /// </summary>
        public double ValorOutroRecebido { get; set; }

        /// <summary>
        /// Código do índice econômico utilizado para o cálculo de juros/multa.
        /// </summary>
        public int CodigoIndicadorEconomicoUtilizadoInadimplencia { get; set; }
    }
}