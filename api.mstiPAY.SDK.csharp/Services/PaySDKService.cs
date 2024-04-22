using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Resources;
using api.mstiPAY.SDK.csharp.Services.Interfaces;
using api.mstiPAY.SDK.csharp.Services.Services;

namespace api.mstiPAY.SDK.csharp.Services
{
    public class PaySDKService : IPaySDKService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKService(PaySDKConfigAmbiente ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;

            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);
        }

        public IPaySDKAcessoriosService PAYSDKAcessoriosService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKAcessoriosService(ambienteSDK);
        }

        public IPaySDKBoletoBancarioService PAYSDKBoletoBancarioService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKBoletoBancarioService(ambienteSDK);
        }

        public IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKCartaoOnlineCreditoService(ambienteSDK);
        }

        public IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKCartaoOnlineDebitoService(ambienteSDK);
        }

        public IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKConfiguracoesService(ambienteSDK);
        }

        public IPaySDKStatusServicoService PAYSDKStatusServicoService()
        {
            // # Valida configurações de ambiente
            if(ambienteSDK == null || !ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);

            return new PaySDKStatusServicoService(ambienteSDK);
        }
    }
}