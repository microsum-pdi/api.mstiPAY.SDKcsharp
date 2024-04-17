using api.mstiPAY.SDKcsharp.Entidades.Enums;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Services;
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
            var result = await service.PAYSDKConfiguracoesAmbienteService().AtualizaConfiguracoes(PayloadConfiguracao());
            Assert.True(result == EHttpStatusCode.OK);
        }

        private PaySDKConfiguracoesViewModel PayloadConfiguracao()
        {
            return new()
            {
                UrlNotificacaoQuitacao = "http://192.168.1.250:8080/msti.newpro.WSSecurity/api/gruposempresariais/estabelecimentos/Faturas/webhook",
                ConfigCartaoOnlineCielo_API_3_0 = new()
                {
                    MerchantId  = "4677aec3-9703-4e4e-a5a1-5ea0a23b282c",
                    MerchantKey = "HYXVNJZMBIQDHCYVTDKYTXISIWEWGAGRWRDGBQLY" 
                },
                ConfigAPIBancoDoBrasil = 
                {
                    NumeroConvenio   = "3128557",
                    NumeroCarteira   = "17",
                    NumeroVariacaoCarteira = "35",
                    CodigoModalidade = "1",
                    Agencia          = "452",
                    Conta            = "123873",
                    Homologacao      = new()
                    {
                        Application_key = "835f0bce1b8a7dbaf5a6e55a0ddea4ad",
                        Client_id       = "eyJpZCI6ImY3ZCIsImNvZGlnb1B1YmxpY2Fkb3IiOjAsImNvZGlnb1NvZnR3YXJlIjo3NTAwMiwic2VxdWVuY2lhbEluc3RhbGFjYW8iOjF9",
                        Client_secret   = "eyJpZCI6ImI2OTJmZTEtY2Q1MC00YWRlLThmYjAtNTMxZDkwNTAzZDM3MDAiLCJjb2RpZ29QdWJsaWNhZG9yIjowLCJjb2RpZ29Tb2Z0d2FyZSI6NzUwMDIsInNlcXVlbmNpYWxJbnN0YWxhY2FvIjoxLCJzZXF1ZW5jaWFsQ3JlZGVuY2lhbCI6MSwiYW1iaWVudGUiOiJob21vbG9nYWNhbyIsImlhdCI6MTY5NTgxODM4MzM0N30",
                        NumeroProximaCobranca = 3100000001
                    }
                },
            };
        }
    }
}