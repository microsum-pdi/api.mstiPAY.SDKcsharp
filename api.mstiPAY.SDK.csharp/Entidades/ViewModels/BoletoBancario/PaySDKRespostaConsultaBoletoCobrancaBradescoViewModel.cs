namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario
{
    public class PaySDKRespostaConsultaBoletoCobrancaBradescoViewModel
    {
        /// <summary>
        /// Código do Status HTTP
        /// <para>200 - Operação realizada com sucesso</para>
        /// <para>400 - Parâmetros informados inválidos</para>
        /// <para>412 - Falha ao atender a requisição</para>
        /// <para>500 - Erro inesperado na solicitação</para>
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Código da Transação executada
        /// </summary>
        public string Transacao { get; set; }

        /// <summary>
        /// <para>Quando o campo status for 400, 412 ou 500 serão demonstrados código e mensagem de erro técnica gerado no mainframe/API</para>
        /// <para>Quando o campo status for 200 serão demonstrados código e mensagem de sucesso</para>
        /// </summary>
        public string Mensagem { get; set; }

        /// <summary>
        /// Quando status for 400, 412 ou 500 serão formatados código e mensagem de erro técnica gerado no mainframe/API
        /// </summary>
        public string Causa { get; set; }

        public RespostaConsultaBoletoBradescoViewModel Titulo { get; set; }
    }

    public class RespostaConsultaBoletoBradescoViewModel
    {
        /// <summary>
        /// Agência de Crédito do Beneficiário
        /// </summary>
        public int AgencCred { get; set; }

        /// <summary>
        /// Conta Crédito do Beneficiário
        /// </summary>
        public long CtaCred { get; set; }

        /// <summary>
        /// Dígito da Conta Crédito
        /// </summary>
        public string DigCred { get; set; }

        /// <summary>
        /// Código da Razão da conta
        /// </summary>
        public int RazCred { get; set; }

        /// <summary>
        /// Código da Cartela de Instrução Permanente do Título.
        /// <para>Trata-se de código utilizado para identificar mensagens específicas ao beneficiário, sendo que o mesmo consta no cadastro do Banco.</para>
        /// <para>Quando não houver código cadastrado, será demonstrado zeros "000"</para>
        /// </summary>
        public int Cip { get; set; }

        /// <summary>
        /// Código do Status do Título
        /// <para>01 - A VENCER / VENCIDO</para>
        /// <para>02 - COM PAGAMENTO VINCULADO</para>
        /// <para>03 - COM PAGTO VINCULADO E INSTRUCAO AGENDADA</para>
        /// <para>04 - COM INSTRUCAO DE PROTESTO</para>
        /// <para>05 - COM INSTR.DE PROTESTO E PAGTO VINCULADO</para>
        /// <para>06 - EM PODER DO CARTORIO</para>
        /// <para>07 - COM INSTR. E PEDIDO SUSTACAO - SEM BAIXA</para>
        /// <para>08 - COM INSTR. E PEDIDO SUSTACAO - COM BAIXA</para>
        /// <para>09 - EM CARTORIO E PEDIDO SUSTACAO - S/ BAIXA</para>
        /// <para>10 - EM CARTORIO E PEDIDO SUSTACAO - C/ BAIXA</para>
        /// <para>11 - COM BAIXA SOLICITADA</para>
        /// <para>12 - COM EXECUCAO SOLICITADA</para>
        /// <para>13 - PAGO NO DIA</para>
        /// <para>14 - EM CARTORIO COM PAGAMENTO VINCULADO</para>
        /// <para>15 - INSTR.PED.SUST. - S/ BAIXA - PGTO VINC</para>
        /// <para>16 - INSTR.PED.SUST. - C/ BAIXA - PGTO VINC</para>
        /// <para>17 - CARTORIO PED. SUST.-S/ BAIXA - PGTO VINC</para>
        /// <para>18 - CARTORIO PED. SUST.-C/ BAIXA - PGTO VINC</para>
        /// <para>19 - SUSTADO SEM REMESSA AO CARTORIO</para>
        /// <para>20 - SUSTADO RETIRADO DE CARTORIO</para>
        /// <para>21 - SUSTADO JUDICIALMENTE</para>
        /// <para>22 - PENDENTE NO DISTRIBUIDOR</para>
        /// <para>23 - TITULO COM IRREGULARIDADE</para>
        /// <para>24 - AGUARDANDO APONTAMENTO DE IRREGULARIDADE</para>
        /// <para>25 - AGUARDANDO SOLICIT. DE SUSTACAO C/ BAIXA</para>
        /// <para>26 - AGUARDANDO SOLICIT. DE SUSTACAO S/BAIXA</para>
        /// <para>27 - SOLIC.SUSTACAO C/ENVIO CARTOR. C/BAIXA</para>
        /// <para>28 - SOLIC.SUSTACAO C/ENVIO CARTOR. S/BAIXA</para>
        /// <para>29 - EM CARTORIO COM EDITAL</para>
        /// <para>30 - COM PAGAMENTO RETIDO</para>
        /// <para>31 - COM INSTR NEGATIVACAO</para>
        /// <para>32 - EM PROC NEGATIVACAO</para>
        /// <para>33 - NEGATIVADO</para>
        /// <para>34 - EXCL NEG S/BAIXA</para>
        /// <para>35 - EXCL NEG C/BAIXA</para>
        /// <para>51 - POR ACERTO</para>
        /// <para>52 - BAIXA POR RESGISTRO DUPLICADO</para>
        /// <para>53 - POR DECURSO DE PRAZO</para>
        /// <para>54 - POR MEDIDA JUDICIAL</para>
        /// <para>55 - POR REMESSA (CEB )</para>
        /// <para>56 - COBRADO - POR RASTREAMENTO</para>
        /// <para>57 - CONFORME SEU PEDIDO</para>
        /// <para>58 - PROTESTADO</para>
        /// <para>59 - DEVOLVIDO</para>
        /// <para>60 - ENTREGUE FRANCO DE PAGAMENTO</para>
        /// <para>61 - PAGO</para>
        /// <para>62 - PAGO EM CARTORIO</para>
        /// <para>63 - SUSTADO RETIRADO DE CARTORIO</para>
        /// <para>64 - SUSTADO SEM REMESSA A CARTORIO</para>
        /// <para>65 - TRANSFERIDO PARA DESCONTO</para>
        /// <para>66 - CREDITO EXDD</para>
        /// <para>67 - CREDITO EXDD - PAGO EM CARTORIO</para>
        /// <para>68 - COBRADO - POR BAIXA MANUAL</para>
        /// <para>69 - COBRADO-POR BAIXA MANUAL-PAGO EM CATORIO</para>
        /// <para>70 - TRANSFERENCIA RECEBIVEIS</para>
        /// <para>71 - DEVOLUCAO TRANSF RECEBIVEIS</para>
        /// <para>72 - TRANSF.FUNDOS RECEB./COBRANCA</para>
        /// <para>73 - DEV.FUNDOS RECEB./COBRANCA</para>
        /// <para>98 - POR REGISTRO DUPLICADO</para>
        /// <para>99 - COM REATIVACAO SOLICITADA</para>
        /// </summary>
        public int CodStatus { get; set; }

        /// <summary>
        /// Descrição do Status do Título
        /// <para>01 - A VENCER / VENCIDO</para>
        /// <para>02 - COM PAGAMENTO VINCULADO</para>
        /// <para>03 - COM PAGTO VINCULADO E INSTRUCAO AGENDADA</para>
        /// <para>04 - COM INSTRUCAO DE PROTESTO</para>
        /// <para>05 - COM INSTR.DE PROTESTO E PAGTO VINCULADO</para>
        /// <para>06 - EM PODER DO CARTORIO</para>
        /// <para>07 - COM INSTR. E PEDIDO SUSTACAO - SEM BAIXA</para>
        /// <para>08 - COM INSTR. E PEDIDO SUSTACAO - COM BAIXA</para>
        /// <para>09 - EM CARTORIO E PEDIDO SUSTACAO - S/ BAIXA</para>
        /// <para>10 - EM CARTORIO E PEDIDO SUSTACAO - C/ BAIXA</para>
        /// <para>11 - COM BAIXA SOLICITADA</para>
        /// <para>12 - COM EXECUCAO SOLICITADA</para>
        /// <para>13 - PAGO NO DIA</para>
        /// <para>14 - EM CARTORIO COM PAGAMENTO VINCULADO</para>
        /// <para>15 - INSTR.PED.SUST. - S/ BAIXA - PGTO VINC</para>
        /// <para>16 - INSTR.PED.SUST. - C/ BAIXA - PGTO VINC</para>
        /// <para>17 - CARTORIO PED. SUST.-S/ BAIXA - PGTO VINC</para>
        /// <para>18 - CARTORIO PED. SUST.-C/ BAIXA - PGTO VINC</para>
        /// <para>19 - SUSTADO SEM REMESSA AO CARTORIO</para>
        /// <para>20 - SUSTADO RETIRADO DE CARTORIO</para>
        /// <para>21 - SUSTADO JUDICIALMENTE</para>
        /// <para>22 - PENDENTE NO DISTRIBUIDOR</para>
        /// <para>23 - TITULO COM IRREGULARIDADE</para>
        /// <para>24 - AGUARDANDO APONTAMENTO DE IRREGULARIDADE</para>
        /// <para>25 - AGUARDANDO SOLICIT. DE SUSTACAO C/ BAIXA</para>
        /// <para>26 - AGUARDANDO SOLICIT. DE SUSTACAO S/BAIXA</para>
        /// <para>27 - SOLIC.SUSTACAO C/ENVIO CARTOR. C/BAIXA</para>
        /// <para>28 - SOLIC.SUSTACAO C/ENVIO CARTOR. S/BAIXA</para>
        /// <para>29 - EM CARTORIO COM EDITAL</para>
        /// <para>30 - COM PAGAMENTO RETIDO</para>
        /// <para>31 - COM INSTR NEGATIVACAO</para>
        /// <para>32 - EM PROC NEGATIVACAO</para>
        /// <para>33 - NEGATIVADO</para>
        /// <para>34 - EXCL NEG S/BAIXA</para>
        /// <para>35 - EXCL NEG C/BAIXA</para>
        /// <para>51 - POR ACERTO</para>
        /// <para>52 - BAIXA POR RESGISTRO DUPLICADO</para>
        /// <para>53 - POR DECURSO DE PRAZO</para>
        /// <para>54 - POR MEDIDA JUDICIAL</para>
        /// <para>55 - POR REMESSA (CEB )</para>
        /// <para>56 - COBRADO - POR RASTREAMENTO</para>
        /// <para>57 - CONFORME SEU PEDIDO</para>
        /// <para>58 - PROTESTADO</para>
        /// <para>59 - DEVOLVIDO</para>
        /// <para>60 - ENTREGUE FRANCO DE PAGAMENTO</para>
        /// <para>61 - PAGO</para>
        /// <para>62 - PAGO EM CARTORIO</para>
        /// <para>63 - SUSTADO RETIRADO DE CARTORIO</para>
        /// <para>64 - SUSTADO SEM REMESSA A CARTORIO</para>
        /// <para>65 - TRANSFERIDO PARA DESCONTO</para>
        /// <para>66 - CREDITO EXDD</para>
        /// <para>67 - CREDITO EXDD - PAGO EM CARTORIO</para>
        /// <para>68 - COBRADO - POR BAIXA MANUAL</para>
        /// <para>69 - COBRADO-POR BAIXA MANUAL-PAGO EM CATORIO</para>
        /// <para>70 - TRANSFERENCIA RECEBIVEIS</para>
        /// <para>71 - DEVOLUCAO TRANSF RECEBIVEIS</para>
        /// <para>72 - TRANSF.FUNDOS RECEB./COBRANCA</para>
        /// <para>73 - DEV.FUNDOS RECEB./COBRANCA</para>
        /// <para>98 - POR REGISTRO DUPLICADO</para>
        /// <para>99 - COM REATIVACAO SOLICITADA</para>
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Beneficiário do Título
        /// </summary>
        public Beneficiario Cedente { get; set; }

        /// <summary>
        /// Pagador do Título
        /// </summary>
        public Pagador Sacado { get; set; }

        /// <summary>
        /// Endereço de e-mail do sacado do título
        /// </summary>
        public string EnderecoEma { get; set; }

        /// <summary>
        /// Identificador de rateio de crédito
        /// <para>S = Sim</para>
        /// <para>N = Não</para>
        /// </summary>
        public string Cebp { get; set; }

        /// <summary>
        /// Indicador Débito automático.
        /// <para>“S” = com débito</para>
        /// <para>“N” = sem débito</para>
        /// </summary>
        public string DebitoAuto { get; set; }

        /// <summary>
        /// Indica se o título é com ou sem aceite do devedor (Sacado)
        /// <para>“S” = com aceite</para>
        /// <para>“N” = sem aceite</para>
        /// </summary>
        public string Aceite { get; set; }

        /// <summary>
        /// Sacador/Avalista do Título
        /// </summary>
        public SacadorAvalista Sacador { get; set; }

        /// <summary>
        /// Código da Agência intermediadora da operação do cliente (Identificador do subcentro)
        /// <para>Se houver agencia intermediadora será demonstrada, senão será apresentado o código da agência Operadora</para>
        /// </summary>
        public int Cense { get; set; }

        /// <summary>
        /// Código da Agencia Operadora
        /// </summary>
        public int AgenOper { get; set; }

        /// <summary>
        /// Código do Banco Depositório
        /// </summary>
        public int BcoDepos { get; set; }

        /// <summary>
        /// Código da Agencia Depositório
        /// </summary>
        public int AgenDepos { get; set; }

        /// <summary>
        /// Seu Número do Título
        /// </summary>
        public string Snumero { get; set; }

        /// <summary>
        /// Espécie do Documento do Título
        /// </summary>
        public string EspecDocto { get; set; }

        /// <summary>
        /// Descrição Espécie
        /// </summary>
        public string DescrEspec { get; set; }

        /// <summary>
        /// Data de Registro (Formato: AAAAMMDD)
        /// </summary>
        public string DataReg { get; set; }

        /// <summary>
        /// Data de Emissão (Formato: AAAAMMDD)
        /// </summary>
        public string DataEmis { get; set; }

        /// <summary>
        /// Data Vencimento (Formato: DD/MM/AAAA)
        /// </summary>
        public string DataVencto { get; set; }

        /// <summary>
        /// Especificação da Moeda
        /// <para>Exemplo: R$</para>
        /// </summary>
        public string EspecMoeda { get; set; }

        /// <summary>
        /// Quantidade de moeda do valor do título. Se moeda for Real ficará com zeros
        /// </summary>
        public long QtdeMoeda { get; set; }

        /// <summary>
        /// Quantidade de Casas decimais
        /// <para>Exemplo: 2</para>
        /// </summary>
        public int QtdeCas { get; set; }

        /// <summary>
        /// Descrição Moeda
        /// <para>Exemplo: R$</para>
        /// </summary>
        public string DescrMoeda { get; set; }

        /// <summary>
        /// Valor do título. Se moeda for real conterá o valor do título, senão conterá zeros.
        /// </summary>
        public long ValMoeda { get; set; }

        /// <summary>
        /// Valor do IOF
        /// </summary>
        public long ValorIof { get; set; }

        /// <summary>
        /// Valor do Abatimento
        /// </summary>
        public long ValAbat { get; set; }

        /// <summary>
        /// Data da Multa (Formato: DDMMAAAA)
        /// </summary>
        public string DataMulta { get; set; }

        /// <summary>
        /// Quantidade de dias, após vencimento, para início da incidência de multa
        /// </summary>
        public int DiasMulta { get; set; }

        /// <summary>
        /// Valor da Multa
        /// </summary>
        public long ValMulta { get; set; }

        /// <summary>
        /// Qtde. Casas Decimais do valor da Multa
        /// <para>Exemplo: 2</para>
        /// </summary>
        public int QtdeCasMul { get; set; }

        /// <summary>
        /// Código do Valor da Multa
        /// <para>1-Valor</para>
        /// <para>2-Percentual</para>
        /// </summary>
        public int CodValMul { get; set; }

        /// <summary>
        /// Descrição da multa
        /// <para>Ex.VALOR FIXO ou TAXA MENSAL ou ISENTO</para>
        /// </summary>
        public string DescrMulta { get; set; }

        /// <summary>
        /// Data para cobrança de juros (Formato: DDMMAAAA)
        /// </summary>
        public string DataPerm { get; set; }

        /// <summary>
        /// Quantidade de dias, após o vencimento, para incidência de juros
        /// </summary>
        public int DiasJuros { get; set; }

        /// <summary>
        /// Valor de Juros
        /// </summary>
        public long ValPerm { get; set; }

        /// <summary>
        /// Código de juros (Código da comissão de permanência)
        /// </summary>
        public int CodComisPerm { get; set; }

        /// <summary>
        /// Data do Desconto 1 (Formato: DDMMAAAA)
        /// </summary>
        public string DataDesc1 { get; set; }

        /// <summary>
        /// Valor do Desconto 1
        /// </summary>
        public long ValDesc1 { get; set; }

        /// <summary>
        /// Qtde. Casas Decimais 1
        /// <para>Exemplo: 2</para>
        /// </summary>
        public int QtdeCasDe1 { get; set; }

        /// <summary>
        /// Código Valor Desconto 1
        /// <para>1-Valor</para>
        /// <para>2-Percentual</para>
        /// </summary>
        public int CodValDe1 { get; set; }

        /// <summary>
        /// Descrição do Código do Valor do Desconto 1
        /// </summary>
        public string DescrDesc1 { get; set; }

        /// <summary>
        /// Data do Desconto 2 (Formato: DDMMAAAA)
        /// </summary>
        public string DataDesc2 { get; set; }

        /// <summary>
        /// Valor do Desconto 2
        /// </summary>
        public long ValDesc2 { get; set; }

        /// <summary>
        /// Qtde. Casas Decimais 2
        /// <para>Exemplo: 2</para>
        /// </summary>
        public int QtdeCasDe2 { get; set; }

        /// <summary>
        /// Código Valor Desconto 2
        /// <para>2-Valor</para>
        /// <para>2-Percentual</para>
        /// </summary>
        public int CodValDe2 { get; set; }

        /// <summary>
        /// Descrição do Código do Valor do Desconto 2
        /// </summary>
        public string DescrDesc2 { get; set; }

        /// <summary>
        /// Data do Desconto 3 (Formato: DDMMAAAA)
        /// </summary>
        public string DataDesc3 { get; set; }

        /// <summary>
        /// Valor do Desconto 3
        /// </summary>
        public long ValDesc3 { get; set; }

        /// <summary>
        /// Qtde. Casas Decimais 3
        /// <para>Exemplo: 2</para>
        /// </summary>
        public int QtdeCasDe3 { get; set; }

        /// <summary>
        /// Código Valor Desconto 3
        /// <para>3-Valor</para>
        /// <para>2-Percentual</para>
        /// </summary>
        public int CodValDe3 { get; set; }

        /// <summary>
        /// Descrição do Código do Valor do Desconto 3
        /// </summary>
        public string DescrDesc3 { get; set; }

        /// <summary>
        /// Data da Instrução de Protesto
        /// </summary>
        public string DataInstr { get; set; }

        /// <summary>
        /// Quantidade de dias para protesto automático
        /// </summary>
        public int DiasProt { get; set; }

        /// <summary>
        /// Data Cartório
        /// </summary>
        public string DataCartor { get; set; }

        /// <summary>
        /// Número do Cartório
        /// </summary>
        public string NumCartor { get; set; }

        /// <summary>
        /// Número do Protocolo
        /// </summary>
        public string NumProtoc { get; set; }

        /// <summary>
        /// Data da solicitação de sustação do protesto
        /// </summary>
        public string DataPedSus { get; set; }

        /// <summary>
        /// Data da efetivação da sustação de protesto
        /// </summary>
        public string DataSust { get; set; }

        /// <summary>
        /// Valor de despesas cartorárias
        /// </summary>
        public long DespCart { get; set; }

        /// <summary>
        /// Código do banco centralizador de protesto
        /// </summary>
        public int BcoCentr { get; set; }

        /// <summary>
        /// Código da Agencia centralizadora de protesto
        /// </summary>
        public int AgeCentr { get; set; }

        /// <summary>
        /// Acessório escritural
        /// </summary>
        public long AcessEsc { get; set; }

        /// <summary>
        /// Identifica tipo de endosso referente ao título de cobrança.
        /// <para>T = TRANSLATIVO</para>
        /// <para>M = MANDATORIO</para>
        /// </summary>
        public string TipEndo { get; set; }

        /// <summary>
        /// Código Origem de instrução do Protesto
        /// </summary>
        public int OriProt { get; set; }

        /// <summary>
        /// Título transferido do desconto
        /// <para>S = Sim</para>
        /// <para>N = Não</para>
        /// </summary>
        public string Corige35 { get; set; }

        /// <summary>
        /// Tipo do Vencimento
        /// <para>0 = Data fixa</para>
        /// <para>1 = Contra apresentação</para>
        /// <para>2 = A vista</para>
        /// </summary>
        public int CtpoVencto { get; set; }

        /// <summary>
        /// Código Inscrição Protesto
        /// </summary>
        public int CodInscrProt { get; set; }

        /// <summary>
        /// Quantidade Dias Decurso de Prazo
        /// </summary>
        public int QtdDiasDecurPrz { get; set; }

        /// <summary>
        /// Código Controle Particionado
        /// </summary>
        public string CtrlPartic { get; set; }

        /// <summary>
        /// Dias de Comissão Permanente
        /// </summary>
        public int DiasComisPerm { get; set; }

        /// <summary>
        /// Valor Comissão Permanente
        /// </summary>
        public long QmoedaComisPerm { get; set; }

        /// <summary>
        /// Indicador título Parcelado
        /// <para>S = Sim</para>
        /// <para>N = Não</para>
        /// </summary>
        public string IndTitParceld { get; set; }

        /// <summary>
        /// Indicador Parcela Principal
        /// <para>S = Sim</para>
        /// <para>N = Não</para>
        /// </summary>
        public string IndParcelaPrin { get; set; }

        /// <summary>
        /// Indicador Boleto DDA
        /// <para>S = Sim</para>
        /// <para>N = Não</para>
        /// </summary>
        public string IndBoletoDda { get; set; }

        /// <summary>
        /// Código de Barra
        /// </summary>
        public string CodBarras { get; set; }

        /// <summary>
        /// Linha Digitável
        /// </summary>
        public string linhaDig { get; set; }

        /// <summary>
        /// Valor original Boleto
        /// </summary>
        public long ValorMoedaBol { get; set; }

        /// <summary>
        /// Data Vencimento Boleto (Formato: DD/MM/AAAA)
        /// </summary>
        public string DataVenctoBol { get; set; }

        /// <summary>
        /// Data Limite do Pagamento (Formato: DD/MM/AAAA)
        /// </summary>
        public string DataLimitePgt { get; set; }

        /// <summary>
        /// Data da Impressão, Data que foi realizada a consulta (Formato: DDMMAAAA)
        /// </summary>
        public int DataImpressao { get; set; }

        /// <summary>
        /// Hora da Impressão, Hora que foi realizada a consulta (Formato: HHMMSS) 
        /// </summary>
        public int HoraImpressao { get; set; }

        /// <summary>
        /// Identificador Título DDA
        /// </summary>
        public long IdentTitDda { get; set; }

        /// <summary>
        /// Indicador Exibição linha digitável
        /// </summary>
        public string ExibeLinDig { get; set; }

        /// <summary>
        /// Permite Pagamento Parcial
        /// </summary>
        public string PermitePgtoParcial { get; set; }

        /// <summary>
        /// Quantidade de Pagamento Parcial
        /// </summary>
        public int QtdePgtoParcial { get; set; }

        /// <summary>
        /// Data do Pagamento (Formato: DDMMAAAA)
        /// <para>Obs.: Caso não tenha sido pago retornará zerado</para>
        /// </summary>
        public int DtPagto { get; set; }

        /// <summary>
        /// Valor do Pagamento
        /// <para>Obs.: Caso não tenha sido pago retornará zerado</para>
        /// </summary>
        public long VlrPagto { get; set; }

        /// <summary>
        /// Quantidade Pagamento
        /// </summary>
        public int QtdPagto { get; set; }

        /// <summary>
        /// Banco Processado Pagamento
        /// </summary>
        public int BcoProc { get; set; }

        /// <summary>
        /// Agência Processado Pagamento
        /// </summary>
        public int AgeProc { get; set; }

        /// <summary>
        /// Baixa do Título
        /// </summary>
        public Baixa Baixa { get; set; }
    }

    public class Beneficiario
    {
        /// <summary>
        /// CNPJ do Cedente/Beneficiário
        /// </summary>
        public string Cnpj { get; set; }

        /// <summary>
        /// Nome do Cedente/Beneficiário
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Endereço do Cedente/Beneficiário
        /// </summary>
        public string Endereco { get; set; }

        /// <summary>
        /// Número do Endereço do Cedente/Beneficiário
        /// </summary>
        public string Numero { get; set; }

        /// <summary>
        /// Complemento do Endereço do Cedente/Beneficiário
        /// </summary>
        public string Complemento { get; set; }

        /// <summary>
        /// Bairro do Endereço do Cedente/Beneficiário
        /// </summary>
        public string Bairro { get; set; }

        /// <summary>
        /// Cep do Endereço do Cedente/Beneficiário
        /// </summary>
        public int Cep { get; set; }

        /// <summary>
        /// Complemento do Cep do Endereço do Cedente/Beneficiário
        /// </summary>
        public int Cepc { get; set; }

        /// <summary>
        /// Cidade do Endereço do Cedente/Beneficiário
        /// </summary>
        public string Cidade { get; set; }

        /// <summary>
        /// UF do Endereço do Cedente/Beneficiário
        /// </summary>
        public string Uf { get; set; }
    }

    public class Pagador
    {
        /// <summary>
        /// CNPJ do Sacado
        /// <para>Obs.: Caso seja um CPF as posições que tratam da filial virá com zeros.</para>
        /// <para>Ex.: 340266998000062</para>
        /// </summary>
        public long Cnpj { get; set; }

        /// <summary>
        /// Nome do Sacado/Pagador
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Endereço do Sacado/Pagador
        /// </summary>
        public string Endereco { get; set; }

        /// <summary>
        /// Bairro do Endereço do Sacado/Pagador
        /// </summary>
        public string Bairro { get; set; }

        /// <summary>
        /// Bairro do Endereço do Sacado/Pagador
        /// </summary>
        public int Cep { get; set; }

        /// <summary>
        /// Complemento do Cep do Endereço do Sacado/Pagador
        /// </summary>
        public int Cepc { get; set; }

        /// <summary>
        /// Cidade do Endereço do Sacado/Pagador
        /// </summary>
        public string Cidade { get; set; }

        /// <summary>
        /// UF do Endereço do Sacado/Pagador
        /// </summary>
        public string Uf { get; set; }
    }

    public class SacadorAvalista
    {
        /// <summary>
        /// CNPJ do Sacador Avalista
        /// </summary>
        public long Cnpj { get; set; }

        /// <summary>
        /// Nome do Sacador Avalista
        /// </summary>
        public string Nome { get; set; }

        /// <summary>
        /// Endereço do Sacador Avalista
        /// </summary>
        public string Endereco { get; set; }

        /// <summary>
        /// Cep do Endereço do Sacador Avalista
        /// </summary>
        public int Cep { get; set; }

        /// <summary>
        /// Complemento do Cep do Endereço do Sacador Avalista
        /// </summary>
        public int Cepc { get; set; }

        /// <summary>
        /// Cidade do Endereço do Sacador Avalista
        /// </summary>
        public string Cidade { get; set; }

        /// <summary>
        /// UF do Endereço do Sacador Avalista
        /// </summary>
        public string Uf { get; set; }
    }

    public class Baixa
    {
        /// <summary>
        /// Código da Baixa
        /// </summary>
        public int Codigo { get; set; }

        /// <summary>
        /// Descrição da Baixa
        /// <para>51 POR ACERTO</para>
        /// <para>52 BAIXA POR RESGISTRO DUPLICADO</para>
        /// <para>53 POR DECURSO DE PRAZO</para>
        /// <para>54 POR MEDIDA JUDICIAL</para>
        /// <para>55 POR REMESSA(CEB )</para>
        /// <para>56 COBRADO - POR RASTREAMENTO</para>
        /// <para>57 CONFORME SEU PEDIDO</para>
        /// <para>58 PROTESTADO</para>
        /// <para>59 DEVOLVIDO</para>
        /// <para>60 ENTREGUE FRANCO DE PAGAMENTO</para>
        /// <para>61 PAGO</para>
        /// <para>62 PAGO EM CARTORIO</para>
        /// <para>63 SUSTADO RETIRADO DE CARTORIO</para>
        /// <para>64 SUSTADO SEM REMESSA A CARTORIO</para>
        /// <para>66 CREDITO EXDD</para>
        /// <para>67 CREDITO EXDD - PAGO EM CARTORIO</para>
        /// <para>68 COBRADO - POR BAIXA MANUAL</para>
        /// <para>69 COBRADO-POR BAIXA MANUAL-PAGO EM CATORIO</para>
        /// </summary>
        public string Descrição { get; set; }

        /// <summary>
        /// Data da Baixa (Formato: DDMMAAAA)
        /// </summary>
        public int Data { get; set; }
    }
}
