using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Resources;
using NJsonSchema.Annotations;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.CartaoOnline
{
    [JsonSchemaExtensionData("example", 
    @"
        {
            ""Ambiente"": ""Homologação"",
            ""Integradora"": ""Cielo_API_eCommerce"",
            ""NumeroPedidoVenda"": ""A1B2C3"",
            ""IdFatura"": ""Numero_Da_Fatura"",
            ""Cliente"": {
                ""Nome"": ""Comprador crédito completo"",
                ""Status"": ""EXISTING"",
                ""Email"": ""compradorteste@teste.com"",
                ""DataNascimento"": ""1991-01-02"",
                ""NumeroDocumento"": ""000.000.000-00"",
                ""TipoDocumento"": ""CPF"",
                ""Endereco"": {
                ""Rua"": ""Rua Teste"",
                ""Numero"": ""123"",
                ""Complemento"": ""AP 123"",
                ""CEP"": ""74000-000"",
                ""Cidade"": ""Goiânia"",
                ""UF"": ""GO"",
                ""Pais"": ""BRA"",
                ""Bairro"": ""Centro""
                },
                ""EnderecoEntrega"": {
                ""Rua"": ""Rua Teste"",
                ""Numero"": ""123"",
                ""Complemento"": ""AP 123"",
                ""CEP"": ""74000-000"",
                ""Cidade"": ""Goiânia"",
                ""UF"": ""GO"",
                ""Pais"": ""BRA"",
                ""Bairro"": ""Centro""
                }
            },
            ""Pagamento"": {
                ""Valor"": 900,
                ""Moeda"": ""BRL"",
                ""Pais"": ""BRA"",
                ""UrlRetornoAutenticacao"": ""http://microsum.com.br/"",
                ""Provedor"": ""Cielo"",
                ""TaxaDeServico"": 0,
                ""Descricao"": ""amiPAY"",
                ""Parcelas"": 3,
                ""TipoParcelamento"": ""ByMerchant"",
                ""ExecutarCaptura"": true,
                ""ExecutarAutenticacao"": false,
                ""NegociacaoDeCriptomoeda"": false,
                ""NumeroBilheteAereo"": ""123456789abc"",
                ""Cartao"": {
                ""Numero"": ""1234123412341231"",
                ""NomeTitular"": ""Teste Holder"",
                ""Validade"": ""12/30"",
                ""CodigoSeguranca"": ""123"",
                ""SalvarCartao"": true,
                ""Bandeira"": ""Visa""
                }
            }
        }
    ")]
    public class PaySDKTransacaoCartaoOnlineRequisicaoViewModel : PaySDKCartaoOnlineBaseViewModel
    {
        /// <summary>
        /// Informações do pagamento
        /// </summary>
        public PaySDKPagamentoCartaoOnlineRequisicaoViewModel Pagamento { get; set; }

        public PaySDKTransacaoCartaoOnlineRequisicaoViewModel() { }

        public PaySDKTransacaoCartaoOnlineRequisicaoViewModel(EPaySDKCartaoOnlineIntegradora? integradora, 
                                                     string numeroPedidoVenda, 
                                                     PaySDKDadosClienteCartaoOnlineViewModel cliente, 
                                                     PaySDKPagamentoCartaoOnlineRequisicaoViewModel pagamento)
        {
            Integradora       = integradora;
            NumeroPedidoVenda = numeroPedidoVenda;
            Cliente           = cliente;
            Pagamento         = pagamento;

            //Adiciona o cliente na lista de itens validaveis
            if (cliente != null)
            {
                AddNotifications(cliente);
            }

            //Adiciona o pagamento na lista de itens validaveis
            if (cliente != null)
            {
                AddNotifications(pagamento);
            }

            ExecutaValidacoes();
        }

        private void ExecutaValidacoes()
        {
            if (Integradora == null) AddNotification("VendaCartaoOnlineVM.Cliente", PaySDKDicionario.VendaCartaoOnlineVM_Integradora);
            if (Cliente == null) AddNotification("VendaCartaoOnlineVM.Cliente", PaySDKDicionario.VendaCartaoOnlineVM_Pagamento);
            if (Pagamento == null) AddNotification("VendaCartaoOnlineVM.Pagamento", PaySDKDicionario.VendaCartaoOnlineVM_Cartao);
            if (Pagamento.Cartao == null) AddNotification("VendaCartaoOnlineVM.Cartao", PaySDKDicionario.VendaCartaoOnlineVM_Cliente);
        }

    }
}