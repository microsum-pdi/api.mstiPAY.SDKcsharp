using api.mstiPAY.SDK.csharp.Entidades.Enums;
using api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base;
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
            ""IdFatura"": ""123456789"",
            ""Descricao"": ""Exemplo"",
            ""Vencimento"": ""2026-03-23"",
            ""Valor"": 10000
        },
        ""Opcoes"": {
            ""Tipos"": [
                2,
                0
            ],
            ""Parcelas"": 3,
            ""Multa"": ""100"",
            ""Juro"": ""033""
        }
    }")]
    public class PaySDKDadosPagamentoViewModel : PaySDKNotificavel
    {   
        public EPaySDKTipoAmbiente Ambiente { get; set; }

        /// <summary> 
        /// URL através da qual o sistema gerador do link de pagamentos será informado sobre quando e como o pagamento da fatura foi efetuado. 
        /// 
        /// <para>A amiPay, fará uma requisição do tipo POST, assim que o pagamento for efetuado, no seguinte formato:</para> 
        /// 
        /// <para>curl --location --request POST 'http://endereço_notificacao_pagamento_do_sistema_gerador_da_fatura' \</para> 
        /// <para>--header 'Content-Type: application/json' \</para> 
        /// <para>--data-raw '{</para> 
        /// <para>    "IdFatura": "Id_da_Fatura",</para> 
        /// <para>    "PayID": "6220da0ec912781016a1fa27",</para> 
        /// <para>    "Data": "yyyy-MM-dd",</para> 
        /// <para>    "Hora": "hh:mm:ss",</para> 
        /// <para>    "Valor": "150099",</para> 
        /// <para>    "Forma": "boleto/credito/debito"</para> 
        /// <para>}'</para> 
        /// <para></para> 
        /// <para>Atenção:</para> 
        /// <para> - O endpoint não deverá exigir nenhum tipo de autenticação;</para> 
        /// <para> - Não haverá retentativas de notificação. Portanto o serviço deve estar disponível a maior parte possível do tempo</para> 
        /// </summary> 
        public string UrlWebHook { get; set; }  
        
        public PaySDKDadosPagadorViewModel Pagador { get; set; }
        
        public PaySDKFaturaViewModel Fatura { get; set; }
        
        public PaySDKPagamentoOpcoesViewModel Opcoes { get; set; }

        public PaySDKDadosPagamentoViewModel() { }

        public PaySDKDadosPagamentoViewModel(EPaySDKTipoAmbiente ambiente,
                                             string urlWebHook,
                                             PaySDKDadosPagadorViewModel pagador,
                                             PaySDKFaturaViewModel fatura,
                                             PaySDKPagamentoOpcoesViewModel opcoes)
        {
            Ambiente   = ambiente;
            UrlWebHook = urlWebHook;
            Pagador    = pagador;
            Fatura     = fatura;
            Opcoes     = opcoes;
        }
    }

}