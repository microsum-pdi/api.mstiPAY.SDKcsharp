using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using Newtonsoft.Json;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKBoletoRequisicaoViewModel : PaySDKNotificavel
    {
        [JsonProperty(Order = 1)]
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        [JsonProperty(Order = 2)]
        public EPaySDKBancoBoleto Banco { get; set; }

        /// <summary>
        /// Data de emissão do boleto (formato "yyyy-MM-dd").
        /// </summary>
        [JsonProperty(Order = 3)]
        public string DataEmissao { get; set; }

        /// <summary>
        /// Data de vencimento do boleto (formato "yyyy-MM-dd").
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
        public PaySDKBoletoDescontoPadrao Desconto { get; set; }

        /// <summary>
        /// Define a ausência ou a forma como será concedido o desconto para o Título de Cobrança para o segundo desconto
        /// </summary>
        [JsonProperty(Order = 19)]
        public PaySDKBoletoDescontoBase SegundoDesconto { get; set; }

        /// <summary>
        /// Define a ausência ou a forma como será concedido o desconto para o Título de Cobrança para o terceiro desconto
        /// </summary>
        [JsonProperty(Order = 20)]
        public PaySDKBoletoDescontoBase TerceiroDesconto { get; set; }

        [JsonProperty(Order = 21)]
        public PaySDKBoletoJurosMora JurosMora { get; set; }

        [JsonProperty(Order = 22)]
        public PaySDKBoletoMulta Multa { get; set; }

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
        public PaySDKBoletoPagador Pagador { get; set; }
        
        /// <summary>
        /// Informações do sacador/avalista do boleto
        /// </summary>
        [JsonProperty(Order = 27)]
        public PaySDKBoletoPagador SacadorAvalista { get; set; }

        /// <summary>
        /// Informações do beneficiário. Quem receberá o valor da cobrança
        /// </summary>
        [JsonProperty(Order = 28)]
        public PaySDKBoletoBeneficiarioFinal BeneficiarioFinal { get; set; }

        /// <summary> 
        /// Código para informar se o boleto terá um QRCode Pix atrelado. Se informado caracter inválido, assumirá 'N'. 
        /// <para>'S' - QRCODE DINAMICO</para> 
        /// <para>'N' - SEM PIX; OUTRO - SEM PIX</para> 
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
    }

    public class PaySDKBoletoDescontoPadrao : PaySDKBoletoDescontoBase
    {
        /// <summary> 
        /// Como o desconto será concedido
        /// <para>SANTANDER:</para>
        /// <para>0 - ISENTO</para>
        /// <para>1 - VLR FIXO ATÉ A DATA INFORMADA</para>
        /// <para>2 - VLR POR ANTECIPAÇÃO DIA CORRIDO</para>
        /// <para>3 - VLR POR ANTECIPAÇÃO DIA ÚTIL</para>
        /// <para>SICOOB:</para>
        /// <para>0 - SEM DESCONTO</para> 
        /// <para>1 - VLR FIXO ATÉ A DATA INFORMADA</para> 
        /// <para>2 - PERCENTUAL ATÉ A DATA INFORMADA</para> 
        /// <para>3 - VLR POR ANTECIPAÇÃO DIA CORRIDO</para> 
        /// <para>4 - VLR POR ANTECIPAÇÃO DIA ÚTIL</para> 
        /// <para>5 - PERCENTUAL POR ANTECIPAÇÃO DIA CORRIDO</para> 
        /// <para>6 - PERCENTUAL POR ANTECIPAÇÃO DIA ÚTIL</para>
        /// <para>BRADESCO / SICREDI:</para>
        /// <para>1 - VALOR</para>
        /// <para>2 - PERCENTUAL</para>
        /// <para>BANCO DO BRASIL:</para>
        /// <para>0 - SEM DESCONTO</para> 
        /// <para>1 - VLR FIXO ATE A DATA INFORMADA</para> 
        /// <para>2 - PERCENTUAL ATE A DATA INFORMADA</para> 
        /// <para>3 - DESCONTO POR DIA DE ANTECIPACAO</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }
    }

    public class PaySDKBoletoDescontoBase
    {
        /// <summary>
        /// Se tipo > 0, Definir uma data de expiração do desconto, no formato "yyyy-MM-dd".
        /// </summary>
        [JsonProperty(Order = 1)]
        public string DataExpiracao { get; set; }

        /// <summary>
        /// Se tipo = 2, definir uma porcentagem de desconto >= 000 (dois últimos caracteres representam as casas decimais).
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Se tipo = 1, definir um valor de desconto >= 000, (sem casas decimais. Dois últimos caracteres simbolizam os centavos).
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Valor { get; set; }
    }

    public class PaySDKBoletoJurosMora
    {
        /// <summary> 
        /// Código utilizado pela FEBRABAN para identificar o tipo de taxa de juros, sendo: 
        /// <para>BRADESCO / SICREDI: </para>
        /// <para>1 - VALOR</para>
        /// <para>2 - PERCENTUAL</para>
        /// <para>BANCO DO BRASIL / SICOOB: </para> 
        /// <para>0 - DISPENSAR</para> 
        /// <para>1 - VALOR DIA ATRASO</para> 
        /// <para>2 - TAXA MENSAL</para> 
        /// <para>3 - ISENTO.</para> 
        /// Se informado ‘0’ (zero) ou ‘3’ (três), os campos “PERCENTUAL DE JUROS DO TÍTULO” e “VALOR DO JUROS DO TÍTULO” não devem ser informados ou ser informados igual a ‘0’ (zero). 
        /// O valor de juros e multa incidem sobre o valor atual do boleto(valor do boleto - valor de abatimento). 
        /// Tipo de taxa de juros.
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }

        /// <summary>
        /// Data a partir da qual será calculado juros, no formato "yyyy-MM-dd"
        /// <para>Bradesco: Não pode ter um intervalo maior que 100 dias após a Data de Vencimento</para>
        /// <para>Sicoob: Deve ser maior que a data de vencimento do boleto e menor ou igual que data limite de pagamento</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Data { get; set; }

        /// <summary>
        /// Se tipo = 2, definir uma porcentagem de juros >= 000 (dois últimos caracteres representam as casas decimais)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Se tipo = 1, definir um valor de juros >= 000 (dois últimos caracteres representam os centavos)
        /// 
        /// <para>Ex.: "15700" => "R$ 157,00"</para> 
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Valor { get; set; }
    }

    public class PaySDKBoletoMulta
    {
        /// <summary> 
        /// Código para identificação do tipo de multa para o Título de Cobrança, inteiro >= 0, sendo: 
        /// <para>BRADESCO / SICREDI:</para>
        /// <para>1 - VALOR</para>
        /// <para>2 - PERCENTUAL</para>
        /// <para>BANCO DO BRASIL / SICOOB:</para>
        /// <para>0 - Sem multa</para> 
        /// <para>1 - Valor da Multa</para> 
        /// <para>2 - Percentual da Multa</para> 
        /// Se informado ‘0’ (zero) os campos “DATA DE MULTA”, “PERCENTUAL DE MULTA” e “VALOR DA MULTA” não devem ser informados ou ser informados iguais a ‘0’ (zero). 
        /// O valor de juros e multa incidem sobre o valor atual do boleto(valor do boleto - valor de abatimento). 
        /// Como a multa será concedida, inteiro >= 0. 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int Tipo { get; set; }

        /// <summary>
        /// Se tipo > 0, Definir uma data de multa, no formato "yyyy-MM-dd"
        /// <para>No Bradesco, não pode ter um intervalo maior que 100 dias após a Data de Vencimento</para>
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Data { get; set; }

        /// <summary>
        /// Se tipo = 2, definir uma porcentagem de multa >= 000 ((dois últimos caracteres representam as casas decimais)
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Porcentagem { get; set; }

        /// <summary>
        /// Se tipo = 1, definir valor do juros >= 0.00 (formato decimal separado por ".").
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Valor { get; set; }
    }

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

    public class PaySDKBoletoPagador
    {
        /// <summary> 
        /// Código que identifica o tipo de inscrição do Pagador. 
        /// Domínios: 
        /// <para>1 - CPF</para>  
        /// <para>2 - CNPJ</para> 
        /// </summary> 
        [JsonProperty(Order = 1)]
        public int TipoInscricao { get; set; }

        /// <summary>
        /// Número de inscrição do pagador. Para o tipo = 1, informar numero do CPF. Para o tipo = 2, informar numero do CNPJ.
        /// </summary>
        [JsonProperty(Order = 2)]
        public string NumeroInscricao { get; set; }

        /// <summary>
        /// Nome do pagador.
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Nome { get; set; }

        /// <summary>
        /// Número de telefone do pagador
        /// <para>No Bradesco, utilizar formato: 01234567891</para>
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Telefone { get; set; }

        /// <summary>
        /// Email do Pagador
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Email { get; set; }

        /// <summary>
        /// Dados de Endereço do Pagador
        /// </summary>
        [JsonProperty(Order = 6)]
        public EnderecoVM Endereco { get; set;}
    }

    public class EnderecoVM
    {
        /// <summary>
        /// Para o Banco do Brasil, Tipo do endereço
        /// </summary>        
        [JsonProperty(Order = 1)]
        public string TipoEndereco { get; set; }

        /// <summary>
        /// Logradouro (Avenida, Rua, Viela, etc...)
        /// </summary>
        [JsonProperty(Order = 2)]
        public string Logradouro { get; set; }

        /// <summary>
        /// Número
        /// </summary>
        [JsonProperty(Order = 3)]
        public string Numero { get; set; }

        /// <summary>
        /// Nome do Bairro
        /// </summary>
        [JsonProperty(Order = 4)]
        public string Bairro { get; set; }

        /// <summary>
        /// Complemento
        /// </summary>
        [JsonProperty(Order = 5)]
        public string Complemento { get; set; }

        /// <summary>
        /// Cep do Endereço
        /// </summary>
        [JsonProperty(Order = 6)]
        public string Cep { get; set; }

        /// <summary>
        /// Código da Cidade
        /// </summary>
        [JsonProperty(Order = 7)]
        public string CidadeCodigo { get; set; }

        /// <summary>
        /// Descrição/Nome da Cidade
        /// </summary>
        [JsonProperty(Order = 8)]
        public string CidadeDescricao { get; set; }

        /// <summary>
        /// Descrição/Nome da UF
        /// </summary>
        [JsonProperty(Order = 9)]
        public string UFDescricao { get; set; }

        /// <summary>
        /// Código da UF
        /// </summary>
        [JsonProperty(Order = 10)]
        public string UFCodigo { get; set; }

        /// <summary>
        /// Sigla da UF
        /// </summary>
        [JsonProperty(Order = 11)]
        public string UFSigla { get; set; }

        /// <summary>
        /// Código do País
        /// </summary>
        [JsonProperty(Order = 12)]
        public string PaisCodigo { get; set; }

        /// <summary>
        /// Descrição/Nome do País
        /// </summary>
        [JsonProperty(Order = 13)]
        public string PaisDescricao { get; set; }
    }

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