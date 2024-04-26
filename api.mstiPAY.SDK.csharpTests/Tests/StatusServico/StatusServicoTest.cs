using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.StatusServico
{
    public class StatusServicoTest
    {
        // # Teste no publicado
        // private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        
        // # Teste em localhost
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://localhost:5001/");
        
        private readonly PaySDKService service = new(configAmbiente);

        [Fact]
        public async void TEST_HealthCheck()
        {
            var result = await service.PAYSDKStatusServicoService().HealthCheck();
            Assert.True(result.IsSuccessStatusCode());
        }
    }
}