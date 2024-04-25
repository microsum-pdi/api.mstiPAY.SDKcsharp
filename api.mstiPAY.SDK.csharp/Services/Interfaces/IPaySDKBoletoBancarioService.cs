using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKBoletoBancarioService
    {
        /// <summary>
        /// Gera um boleto de cobrança.
        /// </summary>
        /// <param name="entidade">Dados necessários para gerar o boleto de cobrança.</param>
        /// <returns>ResultVM com o dados gerado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoRequisicaoViewModel entidade);
        
        /// <summary>
        /// Atualizar os dados do boleto gerado previamente.
        /// </summary>
        /// <param name="entidade">Novos dados para atualizar o boleto de cobrança.</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel entidade);
        
        /// <summary>
        /// Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto.
        /// </summary>
        /// <param name="id">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string id);
        
        /// <summary>
        /// Realiza um busca de boletos gerados previamente utilizando o ID da transação.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPorID(string id);
        
        /// <summary>
        /// Realiza um busca de boletos gerados previamente utilizando o ID da fatura.
        /// </summary>
        /// <param name="idfatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTransacaoPeloNumeroDaFatura(string idfatura);
        
        /// <summary>
        /// Lista todas as transações paginada.
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define um quais tipo de transações deseja listar.</param>
        /// <param name="limite">Define quando registro buscar por requisição.</param>
        /// <param name="intervalo">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0);
        
        /// <summary>
        /// Busca transação efetuada com uma determidada integradora.
        /// </summary>
        /// <param name="id">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações efetuadas com integradora selecionada.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaCobrancaPelaIntegradora(string id);
        
        /// <summary>
        /// Lista as transações efetuadas em determidada integradora.
        /// </summary>
        /// <param name="ambiente">Ambiente que seja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações que deseja listar.</param>
        /// <param name="banco">Define qual banco deseja pesquisar.</param>
        /// <returns>ResultVm com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BuscaTodasAsCobrancasPeloIntegrador(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoBoleto banco);

        /// <summary>
        /// Solicita à API uma transação pelo ID, onde o retorno será um HTML.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o HTML da transação.</returns>
        Task<IPaySDKResultVM<object>> GerarBoletoEmHtml(string id);

        /// <summary>
        /// Solicita à API uma transação pelo ID, onde o retorno será um PDF.
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com o PDF da transação.</returns>
        Task<IPaySDKResultVM<object>> GerarBoletoEmPdf(string id);
    }
}