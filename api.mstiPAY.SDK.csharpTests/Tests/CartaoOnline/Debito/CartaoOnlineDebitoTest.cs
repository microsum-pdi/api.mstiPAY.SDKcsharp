using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services;
using Newtonsoft.Json;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.CartaoOnline.Debito
{
    public class CartaoOnlineDebitoTest
    {
        // # Teste no publicado
        // private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        // # Teste em localhost
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://localhost:5001/");
        private readonly PaySDKService service = new(configAmbiente);

        [Fact]
        public async void TEST_CriaTransacaoDebito()
        {
            var result = await service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(GeraPayload());
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_ListaTodasTransacoesDebito()
        {
            var result = await service.PAYSDKCartaoOnlineDebitoService().BuscaTodasAsTransacoes();
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_BuscaDadosTrasacaoDebito()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var resultTransacao = await service.PAYSDKCartaoOnlineDebitoService().BuscaTransacaoPorID(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(resultTransacao.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_BuscaTransacaoDebitoPeloFatura()
        {
            var payload = GeraPayload();

            var resultCriaTransacao = await service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(payload);
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var resultTransacao = await service.PAYSDKCartaoOnlineDebitoService().BuscaTransacaoPeloNumeroDaFatura(payload.IdFatura);
            Assert.True(resultTransacao.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_BuscaTransacaoDebitoPelaIntegradora()
        {
            var payload = GeraPayload();

            var resultCriaTransacao = await service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(payload);
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var resultTransacao = await service.PAYSDKCartaoOnlineDebitoService().BuscaTransacoesPeloIntegrador(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(resultTransacao.IsSuccessStatusCode());
        }

        private PaySDKTransacaoCartaoOnlineRequisicaoViewModel GeraPayload()
        {
            return new()
            {
                Ambiente    = EPaySDKTipoAmbiente.Homologação,
                Integradora = EPaySDKCartaoOnlineIntegradora.Cielo_API_eCommerce,
                NumeroPedidoVenda = "A1B2C3",
                IdFatura    = Guid.NewGuid().ToString(),
                Cliente     = new()
                {
                    Nome    = Faker.Name.FullName(),
                    Status  = "EXISTING",
                    Email   = Faker.Internet.Email(),
                    DataNascimento  = Faker.Identification.DateOfBirth().ToString(),
                    NumeroDocumento = "000.000.000-00",
                    TipoDocumento   = "CPF",
                    Endereco        = new()
                    {
                        Rua     = "Rua Teste",
                        Numero  = "123",
                        Complemento = "AP 123",
                        CEP     = "74000-000",
                        Cidade  = "Goiânia",
                        UF      = "GO",
                        Pais    = "BRA",
                        Bairro  = "Centro"
                    },
                    EnderecoEntrega = new()
                    {
                        Rua         = "Rua Teste",
                        Numero      = "123",
                        Complemento = "AP 123",
                        CEP         = "74000-000",
                        Cidade      = "Goiânia",
                        UF          = "GO",
                        Pais        = "BRA",
                        Bairro      = "Centro"
                    } 
                },
                Pagamento = new()
                {
                    Valor                   = 900,
                    Moeda                   = "BRL",
                    Pais                    = "BRA",
                    UrlRetornoAutenticacao  = "http://microsum.com.br/",
                    Provedor                = "Cielo",
                    TaxaDeServico           = 0,
                    Descricao               = "amiPAY",
                    Parcelas                = 3,
                    TipoParcelamento        = "ByMerchant",
                    ExecutarCaptura         = true,
                    ExecutarAutenticacao    = false,
                    NegociacaoDeCriptomoeda = false,
                    NumeroBilheteAereo      = "123456789abc",
                    Cartao                  = new()
                    {
                        Numero          = "5276490497330539",
                        NomeTitular     = "Teste Holder",
                        Validade        = "02/26",
                        CodigoSeguranca = "614",
                        SalvarCartao    = true,
                        Bandeira        = "MasterCard"
                    }
                }
            };
        }
    }
}