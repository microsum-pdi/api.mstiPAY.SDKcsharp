using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.ConfiguracoesAmbiente
{
    public class ConfiguracoesAmbienteTest
    {
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        private readonly PaySDKService service = new(configAmbiente);
        
        [Fact]
        public async void TEST_ConfiguracoesAmbiente()
        {
            var result = await service.PAYSDKConfiguracoesAmbienteService().GetConfiguracoes();
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_AtualizaConfiguracoesAmbiente()
        {
            var resultConfig = await service.PAYSDKConfiguracoesAmbienteService().GetConfiguracoes();
            Assert.True(resultConfig.IsSuccessStatusCode());

            var result = await service.PAYSDKConfiguracoesAmbienteService().AtualizaConfiguracoes(resultConfig?.GetFirstData());
            Assert.True(result == EPaySDKHttpStatusCode.OK);
        }
    }
}