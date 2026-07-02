using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Resources
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDicionario
    {
        public const string INFORMAR_CONFIGURACOES_AMBIENTE = "Necessário informar os dados de configurações de ambiente da PaySDK.";
        public const string ERRO_AO_GERAR_CERTIFICADO = "Não foi possível gerar um certificado digital com os dados recebidos";
        public const string FALHA_DE_CONEXAO_API = "Não foi possível conectar-se a API-Pay";
        public const string ChaveCriptografiaNaoConfigurada = "Necessário configurar a chave de criptografia ('Chaves.CriptografiaAESKey') no arquivo 'appsettings.json'";
        public const string ChaveDePagamentoInvalida = "Não foi possível decodificar a chave de pagamento. Chave de pagamento inválida.";
        public const string LinkAdministrativoInvalido = "Não foi possível decodificar os dados da sessão do link administrativo. Link administrativo inválido.";

        public const string NomeClienteInvalido = "O nome do cliente impresso no cartão, deve ser preenchido";
        public const string IdInvalido = @"Deve ser informado um Id de 24 caracteres no padrão hexadecimal (^[a-fA-F0-9]+$)";

        public const string IdFaturaInvalido = @"Deve ser informado um Id de fatura válido para executar a pesquisa";

        #region Mensages da validação do serviço de geração de link de pagamento

        //Fatura
        public const string LinkDePagamentoDadosInvalidos = @"As informações da fatura devem ser informadas";
        public const string LinkDePagamentoIdFaturaComPagamentoJaRegistrado = @"Já existe um pagamento registrado para este número de fatura";
        public const string LinkDePagamentoPagadorNaoInformado = @"As informações do pagador devem ser informadas";
        public const string LinkDePagamentoFaturaNaoInformada = @"As informações da fatura devem ser informadas";
        public const string LinkDePagamentoOpcoesNaoInformadas = @"As informações de pagamento devem ser informadas";
        public const string LinkDePagamentoOpcoesTiposNãoInformados = @"É necessário pelo menos um tipo de pagamento, revise a lista de Tipos.";
        public const string LinkDePagamentoOpcoesTiposMaisDeUmTipoBoleto = @"A lista de tipos de pagamento contém múltiplos tipos para boleto/cobrança. Apenas um é permitido.";
        public const string LinkDePagamentoOpcoesTiposMaisDeUmTipoCartao = @"A lista de tipos de pagamento contém múltiplos tipos para Cartão. Apenas um é permitido.";
        public const string LinkDePagamentoOpcoesTiposMaisDeUmTipoPix = @"A lista de tipos de pagamento contém múltiplos tipos para Pix. Apenas um é permitido.";
        public const string LinkDePagamentoOpcoesTiposMaisDeUmTipoTEF = @"A lista de tipos de pagamento contém múltiplos tipos para TEF. Apenas um é permitido.";
        public const string LinkDePagamentoOpcoesPercentualJuroInvalido = @" Informe um percentual de juros entre '000' e '100'";
        public const string LinkDePagamentoOpcoesPercentualMultaInvalido = @"Informe um percentual de multa entre '000' e '100'";

        //Pagador/Recebedor 
        public static string LinkDePagamentoNome(string entidade) => $"Nome do {entidade} deve ser informado";
        public static string LinkDePagamentoCPF_CNPJ(string entidade) => $"Deve ser informado um CPF ou CNPJ para o {entidade}";
        public static string LinkDePagamentoTelefone(string entidade) => $"O número do telefone do {entidade} deve ser informado";
        public static string LinkDePagamentoEmail(string entidade) => $"O e-mail do {entidade} deve ser informado";

        public static string LinkDePagamentoNaoInformado(string entidade) => $"As informações do {entidade} devem ser informadas";

        //Endereço do pagador / recebedor 
        public static string LinkDePagamentoEndereco(string entidade) => $"O endereço do {entidade} deve ser informado";
        public static string LinkDePagamentoEnderecoLogradouro(string entidade) => $"O logradouro do endereço do {entidade} deve ser informado";
        public static string LinkDePagamentoEnderecoNumeroOuComplemento(string entidade) => $"O número ou o complemento do endereço do {entidade} deve ser informado";
        public static string LinkDePagamentoEnderecoBairro(string entidade) => $"O bairro do endereço do {entidade} deve ser informado";
        public static string LinkDePagamentoEnderecoCidadeCodigo(string entidade) => $"O código da cidade do endereço do {entidade} deve ser informado";
        public static string LinkDePagamentoEnderecoCidadeDescricao(string entidade) => $"A descrição da cidade do endereço do {entidade} deve ser informada";
        public static string LinkDePagamentoEnderecoUFDescricao(string entidade) => $"A UF do endereço do <{entidade}> deve ser informada";
        public static string LinkDePagamentoEnderecoCEP(string entidade) => $"O CEP do endereço do {entidade} deve ser informado";

        //Opções
        #endregion

        #region Mensagens da validação de vendas com cartão online        
        public const string DadosPagamentoCartaoOnlineInvalidos = "Dados do pagamento cartão online inválidos.";
        public const string VendaCartaoOnlineVM_Pagamento = "Os dados do pagamento devem ser informados";
        public const string VendaCartaoOnlineVM_Integradora = "A integradora que processará a transação, deve ser selecionada";
        public const string VendaCartaoOnlineVM_Cartao = "Os dados do cartão devem ser informados";
        public const string VendaCartaoOnlineVM_Cliente = "Os dados do cliente devem ser informados";                
        #endregion

        #region Mensagens da validação do cliente das vendas com cartão online
        public const string ClienteCartaoOnlineVM_Nome = "O nome do cliente deve ser informado";
        public const string ClienteCartaoOnlineVM_Status = "O status do cadastro do cliente deve ser enviado";
        public const string ClienteCartaoOnlineVM_Email = "O e-mail do cliente deve ser informado";
        public const string ClienteCartaoOnlineVM_DataNascimento = "A data de nascimento do cliente deve ser informado";
        public const string ClienteCartaoOnlineVM_NumeroDocumento = "O número do documento do cliente deve ser informado";
        public const string ClienteCartaoOnlineVM_TipoDocumento = "O tipo do documento do cliente deve ser informado";
        #endregion

        #region Mensagens da validação do cartão das vendas com cartão online
        public const string CartaoCreditoVM_Numero = "O número do cartão de crédito/débido deve ser informado";
        public const string CartaoCreditoVM_NomeTitular = "O nome do titular do cartão de crédito/débido deve ser informado";
        public const string CartaoCreditoVM_Validade = "A validade do cartão de crédito/débido deve ser informada";
        public const string CartaoCreditoVM_CodigoSeguranca = "O código de segurança do cartão de crédito/débido deve ser informado";
        public const string CartaoCreditoVM_SalvarCartao = "Informe se o cartão deverá ser salvo (tokenizado)";
        public const string CartaoCreditoVM_Bandeira = "A bandeira do cartão de crédito/débido deve ser informada";
        public const string CartaoCreditoVM_NenhumaInformacaoFornecida = "Nenhuma informação do cartão foi fornecida";

        #endregion

        #region Mensagens da validação dos dados do cartão das vendas com cartão online
        public const string PagamentoCartaoOnlineVM_Tipo = "O tipo do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_Valor = "O valor do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_Moeda = "A moeda do pagamento deve ser informada";
        public const string PagamentoCartaoOnlineVM_Pais = "O país do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_Provedor = "O provedor do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_TaxaDeServico = "A taxa de serviço do pagamento deve ser informada";
        public const string PagamentoCartaoOnlineVM_Descricao = "A descrição do pagamento deve ser informada";
        public const string PagamentoCartaoOnlineVM_Parcelas = "O número de parcelas do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_TipoParcelamento = "O tipo de parcelamento do pagamento deve ser informado";
        public const string PagamentoCartaoOnlineVM_ExecutarCaptura = "Informe se deve ser executada uma captura para este pagamento";
        public const string PagamentoCartaoOnlineVM_ExecutarAutenticacao = "Informe se deve ser executada autenticação para este pagamento";
        public const string PagamentoCartaoOnlineVM_NegociacaoDeCriptomoeda = "Informe se este pagamento está sendo realizado em uma transação com criptomoedas";
        public const string PagamentoCartaoOnlineVM_NumeroBilheteAereo = "O número do bilhete aéreo deve ser informado";
        #endregion

        #region Mensagens da validação dos dados do dos endereços das vendas com cartão online
        public const string EnderecoCartaoOnlineVM_Rua = "Rua do endereço, deve ser informada";
        public const string EnderecoCartaoOnlineVM_Numero = "Número do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_Complemento = "Complemento do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_CEP = "CEP do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_Cidade = "Cidade do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_UF = "UF do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_Pais = "Pais do endereço, deve ser informado";
        public const string EnderecoCartaoOnlineVM_Bairro = "Bairro do endereço, deve ser informado";
        #endregion

        #region Mensagens da validação das operações de vendas com cartão online
        public const string TransacaoCartaoOnlineNaoEncontrada = @"Não foi possível encontrar uma transação de cartão, através do id fornecido";
        public const string TransacaoCartaoOnlineCancelamentoComSucesso = @"Transação cancelada com sucesso";
        public const string TransacaoCartaoOnlineCapturadaComSucesso = @"Transação capturada com sucesso";
        public const string TransacaoCartaoDadosDoCartaoInvalidos = @"Dados do cartão inválidos";
        #endregion

        #region Mensagens da validação das operações de tokenização do cartão
        public const string TransacaoCartaoTokenizacaoAmbienteInvalido = "Necessário informar o ambiente para a tokenização do cartão";
        public const string TransacaoCartaoTokenizacaoIntegradoraInvalida = "Necessário informar a integradora para a tokenização do cartão";
        public const string TransacaoCartaoTokenizacaoCartaoInvalido = "Necessário informar os dados do cartão para a tokenização";
        public const string TransacaoCartaoTokenizacaoSucesso = "Cartão tokenizado com sucesso";
        public const string TransacaoCartaoTokenizacaoFalha = "Falha ao tokenizar cartão";
        #endregion

        #region Mensagens da validação das operações de geração de boletos
        public const string BoletoCobrancaNaoEncontrada = "Não foi possível encontrar um título através do idTransação fornecido";
        #endregion

        #region Mensagens da validação das operações de geração de boletos do banco do brasil
        public const string BoletoBancoDoBrasilFalhaNaAutenticação = "Erro na autenticação com a API do Banco do Brasil. verifique as configurações de integração com a API do BB";
        #endregion

        #region Mensagens da validação das operações de geração de PIX
        public const string TransacaoPixNaoEncontrada = "Não foi possível encontrar uma transação PIX através do IdTransação fornecido";
        public const string TransacaoPixIdFaturaNaoEncontrada = "Não foi possível encontrar uma transação PIX através do IdFatura fornecido";
        #endregion

        #region Mensagens da validação das operações de geração de TEF
        public const string TransacaoTEFNaoEncontrada = "Não foi possível encontrar uma transação TEF através do IdTransação fornecido";
        public const string TransacaoTEFNSUNaoEncontrado = "Não foi possível encontrar uma transação TEF através do NSU fornecido";
        public const string TransacaoTEFIdFaturaNaoEncontrada = "Não foi possível encontrar uma transação TEF através do IdFatura fornecido";
        public const string TransacaoTEFJaEstaCancelada = "Transação TEF já está CANCELADA na AMIPay";
                
        public const string TransacaoTEFVM_Sistema = "Necessário informar um sistema válido (Elgin, PayGo...)";
        public const string TransacaoTEFVM_Tipo = "Necessário informar um tipo válido (Debito, Credito ou Pix)";
        public const string TransacaoTEFVM_Situacao = "Necessário informar uma situacao válida (Autorizada, Cancelada...)";
        public const string TransacaoTEFVM_Data = "Necessário informar uma Data no formato (yyyy-MM-dd)";
        public const string TransacaoTEFVM_Valor = "O valor da transação deve ser informado. (Sem pontos ou vírgulas os dois últimos números representam as casas decimais)";
        public const string TransacaoTEFVM_IdFatura = "Necessário informar o Id da Fatura";
        
        #endregion
    }
}
