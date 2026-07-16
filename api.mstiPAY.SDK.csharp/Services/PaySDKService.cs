using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Services;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Services;

namespace api.mstiPAY.SDK.csharp.Services
{
    public class PaySDKService : IPaySDKService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKService(PaySDKConfigAmbiente ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;
        }

        /// <summary>
        /// Operações acessórias, relacionadas à pagamentos
        /// </summary>
        /// <returns>Instância do serviço de acessórios.</returns>
        public IPaySDKAcessoriosService PAYSDKAcessoriosService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKAcessoriosService(ambienteSDK);
        }
        
        /// <summary>
        /// Operações relacionadas a cartão online
        /// </summary>
        /// <returns>Instância do serviço de configurações do ambiente.</returns>
        public IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKConfiguracoesService(ambienteSDK);
        }

        /// <summary>
        /// Status do Serviço 
        /// </summary>
        /// <returns>Instância do serviço de status de serviço.</returns>
        public IPaySDKStatusServicoService PAYSDKStatusServicoService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKStatusServicoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cartão de débito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de débito.</returns>
        public IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKCartaoOnlineDebitoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cartão de crédito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de crédito.</returns>
        public IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKCartaoOnlineCreditoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cobrança via boleto bancário
        /// </summary>
        /// <returns>Instância do serviço de cobrança boleto bancário.</returns>
        public IPaySDKBoletoCobrancaService PAYSDKBoletoCobrancaService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKBoletoCobrancaService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a Transações Pix
        /// </summary>
        /// <returns>Instância do serviço de Transações Pix.</returns>
        public IPaySDKPixService PAYSDKPixService()
        {
            ambienteSDK.VerificaConfiguracaoAmbiente();
            return new PaySDKPixService(ambienteSDK);
        }
    }
}