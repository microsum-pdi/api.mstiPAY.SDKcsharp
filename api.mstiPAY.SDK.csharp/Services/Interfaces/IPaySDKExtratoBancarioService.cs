using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.ExtratoBancario;
using System.Threading.Tasks;

namespace api.mstiPAY.SDKcsharp.Services.Interfaces
{
    public interface IPaySDKExtratoBancarioService
    {
        /// <summary>
        /// Retorna o extrato de movimentações bancárias.
        /// </summary>
        /// <param name="filtroExtratoBancario">Filtros para consulta do Extrato.</param>
        /// <returns>ResultVM com o dados do Extrato Bancário.</returns>
        Task<IPaySDKResultVM<PaySDKExtratoBancarioRespostaVM>> ObterExtratoBancario(PaySDKExtratoBancarioFiltroVM filtroExtratoBancario);
    }
}
