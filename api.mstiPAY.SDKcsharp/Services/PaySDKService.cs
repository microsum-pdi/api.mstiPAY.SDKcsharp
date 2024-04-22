using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using api.mstiPAY.SDKcsharp.Services.Interfaces;
using api.mstiPAY.SDKcsharp.Services.Services;

namespace api.mstiPAY.SDKcsharp.Services
{
    public class PaySDKService : IPaySDKService
    {
        private readonly PaySDKConfigAmbiente ambienteSDK;

        public PaySDKService(PaySDKConfigAmbiente ambienteSDK)
        {
            this.ambienteSDK = ambienteSDK;

            // # Valida configurações de ambiente
            if(!ambienteSDK.IsAmbienteValido())
                throw new Exception(PaySDKDicionario.INFORMAR_CONFIGURACOES_AMBIENTE);
        }

        public IPaySDKAcessoriosService PAYSDKAcessoriosService()
        {
            return new PaySDKAcessoriosService(ambienteSDK);
        }

        public IPaySDKBoletoBancarioService PAYSDKBoletoBancarioService()
        {
            return new PaySDKBoletoBancarioService(ambienteSDK);
        }

        public IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService()
        {
            return new PaySDKCartaoOnlineCreditoService(ambienteSDK);
        }

        public IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService()
        {
            return new PaySDKCartaoOnlineDebitoService(ambienteSDK);
        }

        public IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService()
        {
            return new PaySDKConfiguracoesService(ambienteSDK);
        }

        public IPaySDKStatusServicoService PAYSDKStatusServicoService()
        {
            return new PaySDKStatusServicoService(ambienteSDK);
        }
    }
}