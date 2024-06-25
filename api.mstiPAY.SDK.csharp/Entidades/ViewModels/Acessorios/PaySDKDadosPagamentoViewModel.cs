using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDK.csharp.Resources;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [JsonSchemaExtensionData("example",
    @"{
        ""Ambiente"": 1,
        ""Pagador"": {
            ""Nome"": ""Osvaldo Luís Alexandre Fogaça"",
            ""CPFCNPJ"": ""353.728.317-23"",
            ""Telefone"": ""(83) 99904-0373"",
            ""Email"": ""osvaldo_luis_fogaca@pozzer.net"",
            ""Endereco"": {
                ""Logradouro"": ""Rua Garibaldi Teixeira de Carvalho"",
                ""Numero"": ""580"",
                ""Complemento"": ""Sem Complemento"",
                ""Bairro"": ""Jardim Oceania"",
                ""CidadeCodigo"": ""2507507"",
                ""CidadeDescricao"": ""João Pessoa"",
                ""UFDescricao"": ""PB"",
                ""CEP"": ""58037-615""
            }
        },
        ""Fatura"": {
            ""IdFatura"": ""ABC45_123415454"",
            ""Descricao"": ""Descricao da fatura gerada pelo gerador de links de pagamento"",
            ""Vencimento"": ""2024-04-29"",
            ""Valor"": ""10000""
        },
        ""Opcoes"": {
            ""Tipos"": [
                ""Cielo_API_eCommerce"", ""BancoBrasil""
            ],
            ""Parcelas"": 10,
            ""Multa"": {
                ""Porcentagem"": ""100"",
                ""Dias"": ""1""
            },
            ""Juro"": {
                ""Porcentagem"": ""033""
            }
        }
    }")]
    public class PaySDKDadosPagamentoViewModel : PaySDKNotificavel
    {   
        public EPaySDKTipoAmbiente Ambiente { get; set; }
       
        public PaySDKDadosPagadorViewModel Pagador { get; set; }
        
        public PaySDKFaturaViewModel Fatura { get; set; }
        
        public PaySDKPagamentoOpcoesViewModel Opcoes { get; set; }

        public PaySDKDadosPagamentoViewModel() { }

        public PaySDKDadosPagamentoViewModel(
            EPaySDKTipoAmbiente ambiente,
            PaySDKDadosPagadorViewModel pagador,
            PaySDKFaturaViewModel fatura,
            PaySDKPagamentoOpcoesViewModel opcoes
        )
        {
            Ambiente = ambiente;
            Pagador = pagador;
            Fatura = fatura;
            Opcoes = opcoes;

            //Lista de propriedades validaveis
            if (Pagador != null)
                AddNotifications(Pagador);
            if (Fatura != null)
                AddNotifications(Fatura);
            if (Opcoes != null)
                AddNotifications(Opcoes);

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (Pagador == null)
            {
                AddNotification("Pagador", PaySDKDicionario.LinkDePagamentoPagadorNaoInformado);
            }

            if (Fatura == null)
            {
                AddNotification("Fatura", PaySDKDicionario.LinkDePagamentoFaturaNaoInformada);
            }

            if (Opcoes == null)
            {
                AddNotification("Opções", PaySDKDicionario.LinkDePagamentoOpcoesNaoInformadas);
            }
        }
    }

}