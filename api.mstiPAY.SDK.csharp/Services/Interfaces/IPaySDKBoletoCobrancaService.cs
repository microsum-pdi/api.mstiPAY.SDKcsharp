using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKBoletoCobrancaService
    {
        /// <summary>
        /// Registra um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="boleto">Dados necessários para gerar o boleto de cobrança.</param>
        /// <returns>ResultVM com o dados gerado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> GerarCobranca(PaySDKBoletoCriacaoRequisicaoViewModel boleto);
        
        /// <summary>
        /// Atualiza um boleto de cobrança na API do banco selecionado
        /// </summary>
        /// <param name="boleto">Novos dados para atualizar o boleto de cobrança.</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> AtualizarCobranca(PaySDKBoletoAtualizacaoRequisicaoViewModel boleto);
        
        /// <summary>
        /// Obtem todas as cobranças registradas
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define um quais tipo de transações deseja listar.</param>
        /// <param name="limite">Define quando registro buscar por requisição.</param>
        /// <param name="intervalo">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0);

        /// <summary>
        /// Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto
        /// </summary>
        /// <param name="idTransacao">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> BaixarCobranca(string idTransacao);

        /// <summary>
        /// Retorna o resultado do processamento de um registro de cobrança salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobranca(string idTransacao);
        
        /// <summary>
        /// Pesquisa um boleto de cobrança através no número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterTransacaoPeloNumeroDaFatura(string idFatura);
        

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de um registro de cobrança, no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da integradora.</param>
        /// <returns>ResultVM com os dados das transações efetuadas com integradora selecionada.</returns>
        Task<IPaySDKResultVM<PaySDKBoletoRespostaViewModel>> ObterCobrancaAmbienteProcessamento(string idTransacao);
        
        /// <summary>
        /// Obtem todas as cobranças registradas no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="ambiente">Ambiente que seja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações que deseja listar.</param>
        /// <param name="banco">Define qual banco deseja pesquisar.</param>
        /// <returns>ResultVm com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKRetornoConsultaBoletosCobrancaResumidoVM>> ObterTodasAsCobrancasAmbienteProcessamento(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoIntegrador banco);

        /// <summary>
        /// Executa o processo de conciliação de boletos pendentes, de forma síncrona
        /// </summary>
        /// <remarks>
        /// 
        ///  # As ações esperadas são:
        ///  
        /// * Pesquisa os boletos pendentes no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Verifica seus estados na API em que foram registrados;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, atualiza seus estados no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, aciona o webhook de notificação de quitação;
        /// <para></para> 
        /// * Gera e retorna o relatório completo com as possíveis alterações de situação de cada título cobrança.
        /// </remarks>
        /// <returns>O relatório completo com as possíveis alterações de situação de cada título cobrança</returns>
        Task<IPaySDKResultVM<PaySDKBoletoConciliacaoRespostaViewModel>> ConciliarBoletosPendentesSync();

        /// <summary>
        /// Executa o processo de conciliação de boletos pendentes, de forma assíncrona
        /// </summary>
        /// <remarks>
        /// 
        ///  # As ações esperadas são:
        ///  
        /// * Retorna httpStatusCode 200 (ok), para o cliente que fez a requisição. E continua o seguinte fluxo, de forma assíncrona:
        /// <para></para> 
        /// * Pesquisa os boletos pendentes no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Verifica seus estados na API em que foram registrados;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, atualiza seus estados no banco de dados da ami.Pay;
        /// <para></para> 
        /// * Em caso de quitação no ambiente de registro, aciona o webhook de notificação de quitação.
        /// </remarks>
        /// <returns>httpStatusCode 200 (ok)</returns>
        Task<IPaySDKResultVM<string>> ConciliarBoletosPendentesAsync();

        /// <summary>
        /// Gera o boleto em formato html
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o HTML da transação.</returns>
        Task<IPaySDKResultVM<string>> GerarBoletoEmHtml(string idTransacao);

        /// <summary>
        /// Gera o boleto em formato pdf
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com o PDF da transação.</returns>
        Task<IPaySDKResultVM<string>> GerarBoletoEmPdf(string idTransacao);
    }
}