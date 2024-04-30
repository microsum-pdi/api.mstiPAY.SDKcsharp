using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.BoletoBancario;
using api.mstiPAY.SDK.csharp.Services;
using Xunit;

namespace api.mstiPAY.SDKcsharpTests.Tests.BoletoBancario
{
    public class BoletoBancarioTest
    {
        // # Testes no publicado
        // private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://server.ad.microsum.net:9443/PAY/api.mstiPAY");
        
        // # Testes localhost
        private static readonly PaySDKConfigAmbiente configAmbiente = new("2ad82c82c282e816cac0a978dac9fdc534b46bf7", "https://localhost:5001");
        private readonly PaySDKService service = new(configAmbiente);
        
        [Fact]
        public async void TEST_CriaTransacaoBoletoBancario()
        {
            var result = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_ListaTodasTransacaoQuitadasBoletoBancario()
        {
            var result = await service.PAYSDKBoletoBancarioService().ObterTodasAsCobrancas(EPaySDKTipoAmbiente.Homologação, EPaySDKSituacaoBoletoCobranca.Quitado);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_ListaTodasTransacaoPendentesBoletoBancario()
        {
            var result = await service.PAYSDKBoletoBancarioService().ObterTodasAsCobrancas(EPaySDKTipoAmbiente.Homologação, EPaySDKSituacaoBoletoCobranca.Pendente);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_ListaTodasTransacaoCanceladasBoletoBancario()
        {
            var result = await service.PAYSDKBoletoBancarioService().ObterTodasAsCobrancas(EPaySDKTipoAmbiente.Homologação, EPaySDKSituacaoBoletoCobranca.Cancelado);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaTransacaoBoletoPorID()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().ObterCobranca(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaTransacaoBoletoPorIDFatura()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().ObterTransacaoPeloNumeroDaFatura(resultCriaTransacao?.GetFirstData()?.IdFatura);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaTransacaoBoletoPorNumeroFatura()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().ObterTransacaoPeloNumeroDaFatura(resultCriaTransacao?.GetFirstData()?.IdFatura);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_BuscaTransacaoBoletoPorIntegradora()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().ObterCobrancaAmbienteProcessamento(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            Assert.True(result.IsSuccessStatusCode());
        }
        
        [Fact]
        public async void TEST_GeraBoletoHtml()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().GerarBoletoEmHtml(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            
            Assert.True(result.IsSuccessStatusCode());
            Assert.True(result.GetFirstData()?.ToString()?.Length > 0);
        }
        
        [Fact]
        public async void TEST_GeraBoletoPDF()
        {
            var resultCriaTransacao = await service.PAYSDKBoletoBancarioService().GerarCobranca(GeraPayload());
            Assert.True(resultCriaTransacao.IsSuccessStatusCode());

            var result = await service.PAYSDKBoletoBancarioService().GerarBoletoEmPdf(resultCriaTransacao?.GetFirstData()?.IdTransacao);
            
            Assert.True(result.IsSuccessStatusCode());
            Assert.True(result.GetFirstData()?.ToString()?.Length > 0);
        }

        [Fact]
        public async void TEST_ConcilarSync()
        {
            var result = await service.PAYSDKBoletoBancarioService().ConciliarBoletosPendentesSync();
            
            Assert.True(result.IsSuccessStatusCode());
        }

        [Fact]
        public async void TEST_ConcilarAsync()
        {
            var result = await service.PAYSDKBoletoBancarioService().ConciliarBoletosPendentesAsync();
            
            Assert.True(result == EPaySDKHttpStatusCode.OK);
        }

        private PaySDKBoletoRequisicaoViewModel GeraPayload()
        {
            return new()
            {
                Ambiente                     = EPaySDKTipoAmbiente.Homologação,
                Banco                        = EPaySDKBancoBoleto.BancoBrasil,
                DataEmissao                  = DateTime.Now.ToString("yyyy-MM-dd"),
                DataVencimento               = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd"),
                ValorOriginal                = 12345,
                ValorAbatimento              = 1234,
                QuantidadeDiasProtesto       = 0,
                QuantidadeDiasNegativacao    = 0,
                IndicadorAceiteTituloVencido = "S",
                NumeroDiasLimiteRecebimento  = 0,
                CodigoAceite                 = "A",
                IndicadorPermissaoRecebimentoParcial = "N",
                NumeroTituloBeneficiario    = "11PL39321422847",
                CampoUtilizacaoBeneficiario = "TESTE",
                NumeroTituloCliente         = "",
                MensagemBloquetoOcorrencia  = "Texto livre beneficiário para ser impresso no boleto",
                Desconto = new()
                {
                    Tipo          = 2,
                    DataExpiracao = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd"),
                    Porcentagem   = "700"
                },
                SegundoDesconto = new()
                {
                    DataExpiracao = DateTime.Now.AddDays(15).ToString("yyyy-MM-dd"),
                    Porcentagem   = "600"
                },
                TerceiroDesconto= new()
                {
                    DataExpiracao = DateTime.Now.AddDays(20).ToString("yyyy-MM-dd"),
                    Porcentagem   = "500"
                },
                JurosMora = new()
                {
                    Tipo        = 2,
                    Porcentagem = "500"
                },
                Multa = new()
                {
                    Tipo        = 2,
                    Data        = DateTime.Now.AddMonths(3).AddDays(2).ToString("yyyy-MM-dd"),
                    Porcentagem = "500"
                },
                IdFatura = Guid.NewGuid().ToString(),
                Pagador  = new()
                {
                    TipoInscricao   = 1,
                    NumeroInscricao = "96050176876",
                    Nome            = "VALERIO DE AGUIAR ZORZATO",
                    Endereco        = "Avenida Dias Gomes 1970",
                    Cep             = "77458000",
                    Cidade          = "Sucupira",
                    Bairro          = "Centro",
                    Uf              = "TO",
                    Telefone        = "63987654321"
                },
                BeneficiarioFinal = new()
                {
                    TipoInscricao   = 2,
                    NumeroInscricao = "98959112000179",
                    Nome            = "Dirceu Borboleta"
                },
                IndicadorPix = "S"
            };
        }
    }
}