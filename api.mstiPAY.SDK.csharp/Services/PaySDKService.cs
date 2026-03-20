using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Services;
using api.mstiPAY.SDKcsharp.Resources;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Services;
using System;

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
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKAcessoriosService(ambienteSDK);
        }
        
        /// <summary>
        /// Operações relacionadas a cartão online
        /// </summary>
        /// <returns>Instância do serviço de configurações do ambiente.</returns>
        public IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKConfiguracoesService(ambienteSDK);
        }

        /// <summary>
        /// Status do Serviço 
        /// </summary>
        /// <returns>Instância do serviço de status de serviço.</returns>
        public IPaySDKStatusServicoService PAYSDKStatusServicoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKStatusServicoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cartão de débito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de débito.</returns>
        public IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKCartaoOnlineDebitoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cartão de crédito online
        /// </summary>
        /// <returns>Instância do serviço de cartão de crédito.</returns>
        public IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKCartaoOnlineCreditoService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a cobrança via boleto bancário
        /// </summary>
        /// <returns>Instância do serviço de cobrança boleto bancário.</returns>
        public IPaySDKBoletoCobrancaService PAYSDKBoletoCobrancaService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKBoletoCobrancaService(ambienteSDK);
        }

        /// <summary>
        /// Operações relacionadas a Transações Pix
        /// </summary>
        /// <returns>Instância do serviço de Transações Pix.</returns>
        public IPaySDKPixsService PAYSDKPixService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKPixsService(ambienteSDK);
        }
    }
}