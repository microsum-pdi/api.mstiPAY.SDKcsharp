using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;

namespace api.mstiPAY.SDK.csharp.Services.Interfaces
{
    public interface IPaySDKConfiguracoesService
    {
        /// <summary>
        /// Busca os dados de ambiente do consumidor. 
        /// </summary>
        /// <returns>ResultVM com os dados de configurações.</returns>
        Task<IPaySDKResultVM<PaySDKConfiguracoesViewModel>> GetConfiguracoes();
        
        /// <summary>
        /// Permite atualizar os dados de ambiente do consumidor.
        /// </summary>
        /// <param name="data">Novos dados para atualizar dados de ambiente.</param>
        /// <returns>ResultVm com os dados atualizados.</returns>
        Task<EPaySDKHttpStatusCode> AtualizaConfiguracoes(PaySDKConfiguracoesViewModel data);
    }
}