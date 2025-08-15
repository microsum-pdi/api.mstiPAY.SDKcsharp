using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels.Configuracoes;
using System.Threading.Tasks;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKConfiguracoesService
    {
        /// <summary>
        /// Retorna as configurações do ambiente da empresa
        /// </summary>
        /// <returns>ResultVM com os dados de configurações.</returns>
        Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes();
        
        /// <summary>
        /// Atualiza as configurações do ambiente da empresa
        /// </summary>
        /// <param name="data">Novos dados para atualizar dados de ambiente.</param>
        /// <returns>ResultVm com os dados atualizados.</returns>
        Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data);
    }
}