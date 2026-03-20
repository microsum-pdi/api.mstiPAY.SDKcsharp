using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Interfaces;

namespace api.mstiPAY.SDK.csharp.Services
{
    public interface IPaySDKService
    {
        /// <summary>
        /// Operações acessórias, relacionadas à pagamentos
        /// </summary>
        /// <returns>Instância do serviço de acessórios.</returns>
        IPaySDKAcessoriosService PAYSDKAcessoriosService();

        /// <summary>
        /// Operações relacionadas a cartão online
        /// </summary>
        /// <returns>Instância do serviço de configurações do ambiente.</returns>
        IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService();

        /// <summary>
        /// Status do Serviço 
        /// </summary>
        /// <returns>Instância do serviço de status de serviço.</returns>
        IPaySDKStatusServicoService PAYSDKStatusServicoService();

        /// <summary>
        /// Operações relacionadas a cartão de débito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de débito.</returns>
        IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService();

        /// <summary>
        /// Operações relacionadas a cartão de crédito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de crédito.</returns>
        IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService();

        /// <summary>
        /// Operações relacionadas a cobrança via boleto bancário
        /// </summary>
        /// <returns>Instância do serviço de cobrança boleto bancário.</returns>
        IPaySDKBoletoCobrancaService PAYSDKBoletoCobrancaService();

        /// <summary>
        /// Operações relacionadas a Transações Pix
        /// </summary>
        /// <returns>Instância do serviço de Transações Pix.</returns>
        IPaySDKPixsService PAYSDKPixService();
    }
}