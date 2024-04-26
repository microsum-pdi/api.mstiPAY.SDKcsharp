using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Services;
using Newtonsoft.Json;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.Acessorios
{
    public class AcessoriosTest
    {
        // # Teste no publicado
        // private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        
        // # Teste em localhost
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://localhost:5001/");
        
        private readonly PaySDKService service = new(configAmbiente);

        [Fact]
        public async void TEST_GeraLinkPagamento()
        {
            var result      = await service.PAYSDKAcessoriosService().GerarLinkDePagamento(GeneratePayloadRequest());
            var UrlCheckout = result.GetFirstData()?.UrlCheckout;

            Assert.True(result.IsSuccessStatusCode());
            Assert.True(result.GetFirstData()?.Fatura != null);
            Assert.True(UrlCheckout?.Length > 0 && UrlCheckout.Contains("ChavePagamento"));
        }

        [Fact]
        public async void TEST_DecodificaChavePagamento()
        {
            var resultLinkPagamento     = await service.PAYSDKAcessoriosService().GerarLinkDePagamento(GeneratePayloadRequest());
            var ChavePagamento          = resultLinkPagamento?.GetFirstData()?.UrlCheckout?.Split("ChavePagamento=")[1];
            var resultChaveDecodificada = await service.PAYSDKAcessoriosService().DecodificaChaveDePagamento(ChavePagamento);
            
            Assert.True(resultChaveDecodificada.IsSuccessStatusCode());
            Assert.Equal("Agatha Nicole Figueiredo", resultChaveDecodificada?.GetFirstData()?.Pagador?.Nome);
            Assert.Equal(10000, resultChaveDecodificada?.GetFirstData()?.Fatura?.Valor);
        }

        [Fact]
        public async void TEST_BuscaDadosPagamentoPorIDFatura()
        {
            var payload = GeneratePayloadRequest();
            var resultLinkPagamento = await service.PAYSDKAcessoriosService().GerarLinkDePagamento(payload);
            
            Assert.True(resultLinkPagamento.IsSuccessStatusCode());
            
            var result  = await service.PAYSDKAcessoriosService().BuscaPagamentoPorIDFatura(payload[0]?.Fatura?.IdFatura);

            // # Só gerar dados de fatura quando o pagamento é efetuado ou gerado via checkout.
            // # Então neste caso, deve voltar NotFound.
            Assert.True(result.HttpStatusCode == EPaySDKHttpStatusCode.NotFound);
        }
        
        private List<PaySDKDadosPagamentoViewModel> GeneratePayloadRequest()
        {
            PaySDKDadosPagadorViewModel pagador = new()
            {
                Nome     = "Agatha Nicole Figueiredo",
                CPFCNPJ  = "536.572.537-939",
                Telefone = "(21) 98658-1400",
                Email    = "agathanicolefigueiredo@alemponte.com.br",
                Endereco = new()
                {
                    Logradouro      = "Rua Cinquenta",
                    Numero          = "670",
                    Complemento     = "",
                    Bairro          = "Campo Lindo",
                    CidadeCodigo    = "3305554",
                    CidadeDescricao = "Seropédica",
                    UFDescricao     = "RJ",
                    CEP             = "23898-305",
                }
            };

            PaySDKFaturaViewModel fatura = new()
            {
                IdFatura   = Guid.NewGuid().ToString(),
                Descricao  = "Fatura gera automaticamente via tests de SDK.",
                Vencimento = DateTime.Now.AddDays(3).ToString(),
                Valor      = 10000
            };

            PaySDKPagamentoOpcoesViewModel opcoes = new()
            {
                Parcelas = 10,
                Tipos    = new List<EPaySDKTipoIntegrador>(){EPaySDKTipoIntegrador.BancoBrasil}
            };

            var obj = new List<PaySDKDadosPagamentoViewModel>
            {
                new()
                {
                    Ambiente = EPaySDKTipoAmbiente.Homologação,
                    Pagador = pagador,
                    Fatura = fatura,
                    Opcoes = opcoes
                }
            };

            return obj;
        }
    }
}