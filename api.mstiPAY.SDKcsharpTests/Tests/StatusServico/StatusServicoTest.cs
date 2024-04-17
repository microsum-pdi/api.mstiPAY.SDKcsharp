using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Services;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.StatusServico
{
    public class StatusServicoTest
    {
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        private readonly PaySDKService service = new(configAmbiente);

        [Fact]
        public async void TEST_HealthCheck()
        {
            var result = await service.PAYSDKStatusServicoService().HealthCheck();
            Assert.True(result.IsStatusCodeSuccess());
        }

        [Fact]
        public async void TEST_InformacoesCliente()
        {
            var result = await service.PAYSDKStatusServicoService().GetInformacoesCliente();
            Assert.True(result.IsStatusCodeSuccess());
        }
    }
}