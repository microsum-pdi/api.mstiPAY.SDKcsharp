using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Resources;
using NJsonSchema.Annotations;
using System.Runtime.InteropServices;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels
{
    [JsonSchemaExtensionData("example",
    @"{
        ""Ambiente"": ""Homologação"",
        ""Pagador"": {
            ""Nome"": ""Osvaldo Luis Alexandre Fogaca"",
            ""CPFCNPJ"": ""353.728.317-23"",
            ""Telefone"": ""(83) 99904-0373"",
            ""Email"": ""osvaldo_luis_fogaca@pozzer.net"",
            ""Endereco"": {
                ""Logradouro"": ""Rua Garibaldi"",
                ""Numero"": ""580"",
                ""Complemento"": ""Sem Complemento"",
                ""Bairro"": ""Jardim Oceania"",
                ""CidadeCodigo"": ""2507507"",
                ""CidadeDescricao"": ""Joao Pessoa"",
                ""UFDescricao"": ""PB"",
                ""CEP"": ""58037-615""
            }
        },
        ""Recebedor"": {
            ""Nome"": ""Luis Alexandre Fogaca"",
            ""CPFCNPJ"": ""41.261.810/0001-89"",
            ""Telefone"": ""(83) 99904-0373"",
            ""Email"": ""luis_fogaca@pozzer.net"",
            ""Endereco"": {
                ""Logradouro"": ""Rua Garibaldi"",
                ""Numero"": ""580"",
                ""Complemento"": ""Sem Complemento"",
                ""Bairro"": ""Jardim Teste"",
                ""CidadeCodigo"": ""2507507"",
                ""CidadeDescricao"": ""Joao Pessoa"",
                ""UFDescricao"": ""PB"",
                ""CEP"": ""58037-615""
            }
        },
        ""Fatura"": {
            ""IdFatura"": ""ABC45_123415454"",
            ""Descricao"": ""Descricao da fatura"",
            ""Vencimento"": ""2025-04-29"",
            ""Valor"": ""10000""
        },
        ""Opcoes"": {
            ""Tipos"": [
                ""Cielo_API_eCommerce"", 
                ""BancoBrasil_Cobranca"", 
                ""BancoBrasil_PIX"",
                ""Elgin_TEF_Hub""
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
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKDadosPagamentoViewModel : PaySDKNotificavel
    {   
        /// <summary>
        /// Ambiente do pagamento 
        /// </summary>
        public EPaySDKTipoAmbiente Ambiente { get; set; }
       
        /// <summary>
        /// Dados do pagador
        /// </summary>
        public PaySDKDadosPagadorViewModel Pagador { get; set; }

        /// <summary>
        /// Dados do recebedor
        /// </summary>
        public PaySDKDadosRecebedorViewModel Recebedor { get; set; }
        
        /// <summary>
        /// Dados da fatura
        /// </summary>
        public PaySDKFaturaViewModel Fatura { get; set; }
        
        /// <summary>
        /// Opções para pagamento
        /// </summary>
        public PaySDKPagamentoOpcoesViewModel Opcoes { get; set; }

        public PaySDKDadosPagamentoViewModel() { }

        public PaySDKDadosPagamentoViewModel(
            EPaySDKTipoAmbiente ambiente,
            PaySDKDadosPagadorViewModel pagador,
            PaySDKDadosRecebedorViewModel recebedor,
            PaySDKFaturaViewModel fatura,
            PaySDKPagamentoOpcoesViewModel opcoes
        )
        {
            Ambiente = ambiente;
            Pagador = pagador;
            Recebedor = recebedor;
            Fatura = fatura;
            Opcoes = opcoes;

            // Executa as validações dos filhos dessa classe
            Pagador?.ExecutaValidacoes();
            Recebedor?.ExecutaValidacoes();
            Opcoes?.ExecutaValidacoes();

            ExecutaValidacoes();
        }

        [ComVisible(false)]
        public override void ExecutaValidacoes()
        {
            if (Pagador == null)
                AddNotification("Pagador: " + PaySDKDicionario.LinkDePagamentoNaoInformado("pagador"));
            else
                AddNotifications(Pagador.Notifications);

            if (Recebedor == null)
                AddNotification("Recebedor: " + PaySDKDicionario.LinkDePagamentoNaoInformado("recebedor"));
            else
                AddNotifications(Pagador.Notifications);

            if (Opcoes == null)
                AddNotification("Opcoes: " + PaySDKDicionario.LinkDePagamentoOpcoesNaoInformadas);
            else
                AddNotifications(Opcoes.Notifications);
        }
    }
}