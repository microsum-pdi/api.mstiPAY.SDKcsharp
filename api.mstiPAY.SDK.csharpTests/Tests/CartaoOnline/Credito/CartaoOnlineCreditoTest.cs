using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline;
using api.mstiPAY.SDK.csharp.Services;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.CartaoOnline.Credito
{
    public class CartaoOnlineCreditoTest
    {
        // # Teste no publicado
        // private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        // # Teste em localhost
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://localhost:5001/");
        private readonly PaySDKService service = new(configAmbiente);

        [Fact]
        public async void TEST_CriaTransacaoCredito()
        {
            var result = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_ListaTodasTransacoesCredito()
        {
            var result = await service.PAYSDKCartaoOnlineCreditoService().BuscaTodasTransacoes();
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaResultadoTransacaoSalvaNoBanco()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKCartaoOnlineCreditoService().BuscaTransacaoPorID(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_BuscaTransacaoPeloIDFatura()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKCartaoOnlineCreditoService().BuscaTransacaoPeloNumeroFatura(resultCriaTransacao?.GetFirstData()?.IdFatura);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaTransacaoPelaIntegradora()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKCartaoOnlineCreditoService().BuscaTransacoesPeloIntegrador(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_CancelaTransacaoCredito()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKCartaoOnlineCreditoService().CancelarTransacao(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_TokenizarDadosCartaoCredito()
        {
            var result = await service.PAYSDKCartaoOnlineCreditoService().TokenizarCartao(GeraPayloadTokenizar());
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_CapturaValorTransacaoCredito()
        {
            var resultCriaTransacao = await service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            const string NÃO_DISPONÍVEL = "308";
            var result = await service.PAYSDKCartaoOnlineCreditoService().CapturarTransacao(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.HttpStatusCode == EPaySDKHttpStatusCode.BadRequest && result.Messages[0].Contains(NÃO_DISPONÍVEL));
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
                    DataNascimento  = "1991-01-02",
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
    
        private PaySDKTokenizarCartaoCreditoViewModel GeraPayloadTokenizar()
        {
            return new()
            {
                Ambiente    = EPaySDKTipoAmbiente.Homologação,
                Integradora = EPaySDKCartaoOnlineIntegradora.Cielo_API_eCommerce,
                Cartao      = new()
                {
                    Numero          = "4485850725357440",
                    NomeTitular     = "Teste Holder",
                    Validade        = "10/2050",
                    CodigoSeguranca = "536",
                    SalvarCartao    = false,
                    Bandeira        = "Visa"
                }
            };
        }
    }
}