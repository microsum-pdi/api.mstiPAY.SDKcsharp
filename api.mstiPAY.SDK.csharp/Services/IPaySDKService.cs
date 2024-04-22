using api.mstiPAY.SDK.csharp.Services.Interfaces;

namespace api.mstiPAY.SDK.csharp.Services
{
    public interface IPaySDKService
    {
        /// <summary>
        /// Permite realizar operações relacionadas à link de pagamento.
        /// </summary>
        /// <returns>Instância do serviço de acessórios.</returns>
        IPaySDKAcessoriosService PAYSDKAcessoriosService();

        /// <summary>
        /// Permite realizar operações relacionadas à boleto bancário. 
        /// </summary>
        /// <returns>Instância do serviço de boleto bancário.</returns>
        IPaySDKBoletoBancarioService PAYSDKBoletoBancarioService();

        /// <summary>
        /// Permite realizar operações relacionadas ao cartão de crédito.
        /// </summary>
        /// <returns>Instância do serviço de cartão de crédito.</returns>
        IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService();

        /// <summary>
        /// Permite realizar operações relacionadas ao cartão de débito.
        /// </summary>
        /// <returns>Instância do serviço de cartão de débito.</returns>
        IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService();

        /// <summary>
        /// Permite realizar operações relacionadas à configurações do ambiente do consumidor. 
        /// </summary>
        /// <returns>Instância do serviço de configurações do ambiente.</returns>
        IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService();

        /// <summary>
        /// Permite realizar operações relacionadas ao stataus da API e também dados do consumidor. 
        /// </summary>
        /// <returns>Instância do serviço de status de serviço.</returns>
        IPaySDKStatusServicoService PAYSDKStatusServicoService();
    }
}