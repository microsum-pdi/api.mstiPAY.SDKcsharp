using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.TEF;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKTEFService
    {
        /// <summary>
        /// Salva uma transação realizada via TEF
        /// </summary>
        /// <param name="transacaoTEF">Dados da Transação TEF</param>
        /// <returns>ResultVM com o dados salvos na AMIPay, com o IDTransação preenchido.</returns>
        Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> SalvarTransacaoTEF(PaySDKTEFCriarTransacaoVM transacaoTEF);

        /// <summary>
        /// Salva uma operação de cancelamento realizada via TEF
        /// </summary>
        /// <param name="transacaoCancelamentoTEF">Dados da Transação TEF de cancelamento</param>
        /// <returns>ResultVM com o dados de cancelamento salvos na AMIPay.</returns>
        Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> SalvarCancelamentoTEF(PaySDKTEFCancelarTransacaoVM transacaoCancelamentoTEF);

        /// <summary>
        /// Retorna os dados da transação TEF salva no banco de dados da "AMIPay"
        /// </summary>
        /// <param name="id">ID da transação.</param>
        /// <returns>ResultVM com os dados da transação TEF.</returns>
        Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacao(string id);

        /// <summary>
        /// Obtém uma transação TEF através do número da fatura
        /// </summary>
        /// <param name="idFatura">ID da fatura desejada.</param>
        /// <returns>ResultVM com os dados da fatura solicitada.</returns>
        Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTransacaoPeloNumeroDaFatura(string idFatura);

        /// <summary>
        /// Obtém todas as transações TEF registradas
        /// </summary>
        /// <param name="filtroTransacoes">Filtros para a consulta</param>
        /// <returns>ResultVM com a lista de transações relacionada aos parâmetros fornecidos.</returns>
        Task<IPaySDKResultVM<PaySDKTEFRespostaTransacaoVM>> ObterTodasAsTransacoes(PaySDKFiltroTEFVM filtroTransacoes);
    }
}
