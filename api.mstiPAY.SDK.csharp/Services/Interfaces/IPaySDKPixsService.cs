using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Pix;
using System;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKPixsService
    {
        /// <summary>
        /// Registra uma Transação Pix Imediata na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPix">Dados necessários para gerar a Transação Pix.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> GerarCobrancaImediata(PaySDKPixsImediatoCriarTransacaoVM transacaoPix);

        /// <summary>
        /// Registra uma Transação Pix com Vencimento na API do banco selecionado
        /// </summary>
        /// <param name="transacaoPix">Dados necessários para gerar a Transação Pix.</param>
        /// <returns>ResultVM com o dados gerados da operação.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> GerarCobrancaComVencimento(PaySDKPixsVencimentoCriarTransacaoVM transacaoPix);

        /// <summary>
        /// Executa a baixa/cancelamento de uma transação Pix no ambiente de processamento da cobrança
        /// </summary>
        /// <param name="idTransacao">ID da transação</param>
        /// <returns>ResultVM com o resultado da operação.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> BaixarCobranca(string idTransacao);

        /// <summary>
        /// Retorna o resultado do processamento de um registro de transação Pix imediata salvo no banco de dados da "amiPAY"
        /// </summary>
        /// <param name="idTransacao">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacao(string idTransacao);

        /// <summary>
        /// Pesquisa uma transação Pix através do número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura);

        /// <summary>
        /// Obtem todas as cobranças registradas
        /// </summary>
        /// <param name="ambiente">Define qual ambiente deseja lista as transações.</param>
        /// <param name="situacao">Define a situação das transações deseja listar.</param>
        /// <param name="tipoTransacao">Define o tipo das transações</param>
        /// <param name="limit">Define quando registro buscar por requisição.</param>
        /// <param name="skip">Define quando registro ignorar para que então o limite seja aplicado.</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTodasAsTransacoes(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKTipoTransacaoPIX? tipoTransacao, int limit = 100, int skip = 0);

        /// <summary>
        /// Pesquisa e retorna o resultado do processamento de uma transação Pix, no serviço de processamento da transação (API's de terceiros)
        /// </summary>
        /// <param name="idTransacao">Identificador da trasação.</param>
        /// <returns>ResultVM com os dados da transação efetuada com integradora selecionada.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaTransacaoVM>> ObterTransacaoAmbienteProcessamento(string idTransacao);

        /// <summary>
        /// Obtem todas as transações registradas no serviço de processamento da cobrança (API's de terceiros)
        /// </summary>
        /// <param name="ambiente">Ambiente das transações a serem listadas</param>
        /// <param name="tipoTransacao">Define o tipo das transações (Imediata|ComVencimento)</param>
        /// <param name="situacao">Define a Situação das Transações</param>
        /// <param name="banco">Banco das transações efetuadas</param>
        /// <param name="dataInicio">Data inicial da pesquisa. Intervalo máximo: 5 dias. (Formato: yyyy-MM-dd)</param>
        /// <param name="dataFim">Data final da pesquisa. Intervalo máximo: 5 dias. (Formato: yyyy-MM-dd)</param>
        /// <returns>ResultVM com uma lista com os dados das transações relacionadas aos critérios fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKPixsRespostaConsultaTransacoesResumido>> ObterTodasAsTransacoesAmbienteProcessamento(EPaySDKTipoAmbiente ambiente, EPaySDKTipoTransacaoPIX tipoTransacao, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKBancoIntegrador banco, DateTime dataInicio, DateTime dataFim);

        /// <summary>
        /// Retorna a string Base64 que representa o QRCode da Transação Pix
        /// </summary>
        Task<IPaySDKResultVM<string>> ObterQRCodePix(string idTransacao);
    }
}
