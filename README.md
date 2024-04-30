### Introdução 

PAY-SDK é uma ferramenta projetada para facilitar a integração e interação com a API de pagamento AMI-PAY. Com ela você será capaz de gerar link de pagamentos, consultar status, atualizar, utilizar de variadas formas de pagamento e muito mais.

### Overview

A seguir listarei os serviços disponíveis pelo SDK.

- Status de serviço.
- Gerar links de pagamento.
- Cartão Online - Crédito
- Cartão Online - Débito
- Boleto Bancário

---

### Como configurar o SDK

#### Criando instância de ambiente

Para utilizar os recursos que a API disponibiliza, primeiro deve ser feito a configuração dos dados de conexão.

<strong>TOKEN: </strong> Aqui deve ser informado o token que será utilizado para autenticar sua requsição. Se não for setado um token válido, a API negará sua requisição, retornando o StatusCode - 401 (Não autorizado).
<strong>URL: </strong> Aqui deve ser informado a URL de para conectar-se a API. <strong>Exemplo: </strong> https://<domínio>/PAY/api.mstiPAY

```csharp

var configAmbiente = new PaySDKConfigAmbiente(TOKEN, URL);
```

Agora temos um objeto de configuração para comunicar com a API-PAY. Próximo passo precisamos informar este objeto no construtor do serviço do SDK.

#### Criar instância do serviço

O serviço do SDK é o meio na qual você poderá se comunicar com a API-PAY. O SDK fornece por meio das instâncias, facilidades para você consumir os recursos da API-PAY de forma muito simples, onde é necessário apenas chamar as funções correspondentes à rota desejada, bastando apenas atender aos argumentos solicitados.

```csharp
var service = new PaySDKService(configAmbiente);
```

Observando o exemplo acima, nota-se que foi passado como argumento uma variável chamada <strong>"configAmbiente"</strong>, Nele está contido todos os dados necessários para se autenticar e manter a conexão com a API-PAY. 

Feito este processo, você está pronto para utilizar todos os recursos disponíveis pelo SDK.

---

### Acessórios

##### Gera uma lista de links de pagamento (Fatura)

```csharp

service.PAYSDKAcessoriosService().GerarLinkDePagamento(new List<PaySDKDadosPagamentoViewModel>
{
    new()
    {
        Ambiente = EPaySDKTipoAmbiente.Homologação,
        Pagador = new()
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
        },
        Fatura = new()
        {
            IdFatura   = Guid.NewGuid().ToString(),
            Descricao  = "Fatura gera automaticamente via tests de SDK.",
            Vencimento = DateTime.Now.AddDays(3).ToString(),
            Valor      = 10000
        },
        Opcoes = new()
        {
            Parcelas = 10,
            Tipos    = new List<EPaySDKTipoIntegrador>(){EPaySDKTipoIntegrador.BancoBrasil}
        }
    }
});

```

##### Decodifica a chave de pagamento e retorna as informações para gerar um novo pagamento

```csharp
service.PAYSDKAcessoriosService().DecodificaChaveDePagamento(string ChavePagamento);
```

##### Retorna o pagamento, através do id da fatura

```csharp
service.PAYSDKAcessoriosService().BuscaPagamentoPorIDFatura(string IdFatura);
```

---

### Configurações do Ambiente

##### Retorna as configurações do ambiente da empresa
```csharp
service.PAYSDKConfiguracoesAmbienteService().GetConfiguracoes();
```

##### Atualiza as configurações do ambiente da empresa
```csharp
service.PAYSDKConfiguracoesAmbienteService().AtualizaConfiguracoes(new PaySDKConfiguracoesViewModel(){...});
```

---

### Status de serviço

##### Faz uma busca para obter informações sobre API.

```csharp
service.PAYSDKStatusServicoService().HealthCheck();
```
---

### Cartão Online - Débito

##### Faz solicitação para criação de uma transação via cartão de débito online

```csharp
service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(new PaySDKTransacaoCartaoOnlineRequisicaoViewModel(){...});
```

##### Obtem todas as transações efetuadas

```csharp
service.PAYSDKCartaoOnlineDebitoService().GetAll();
```

##### Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"

```csharp
service.PAYSDKCartaoOnlineDebitoService().ObterTransacao(string ID);
```

##### Pesquisa uma transação através no número da fatura

```csharp
service.PAYSDKCartaoOnlineDebitoService().ObterTransacaoPeloNumeroDaFatura(string IdFatura);
```

##### Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)

```csharp
service.PAYSDKCartaoOnlineDebitoService().PesquisaTransacaoAmbienteProcessamento(string ID);
```

---

### Cartão Online - Crédito

##### Faz solicitação para criação de uma transação via cartão de crédito online

```csharp
service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(new PaySDKTransacaoCartaoOnlineRequisicaoViewModel(){...});
```

##### Obtem todas as transações efetuadas

```csharp
service.PAYSDKCartaoOnlineCreditoService().GetAll();
```

##### Executa a captura do valor da uma transação

```csharp
service.PAYSDKCartaoOnlineCreditoService().CapturarTransacao(string ID);
```

##### Retorna o resultado do processamento de uma transação salva no banco de dados da "amiPAY"

```csharp
service.PAYSDKCartaoOnlineCreditoService().ObterTransacao(string ID);
```

##### Pesquisa uma transação através no número da fatura

```csharp
service.PAYSDKCartaoOnlineCreditoService().ObterTransacaoPeloNumeroDaFatura(string IdFatura);
```

##### Pesquisa e retorna o resultado do processamento de uma transação no serviço de processamento da transação (API's de terceiros)

```csharp
service.PAYSDKCartaoOnlineCreditoService().PesquisaTransacaoAmbienteProcessamento(string ID);
```

##### Executa o cancelamento de uma transação

```csharp
service.PAYSDKCartaoOnlineCreditoService().CancelarTransacao(string ID);
```

##### Tokenizar cartão

```csharp
service.PAYSDKCartaoOnlineCreditoService().TokenizarCartao(new PaySDKTokenizarCartaoCreditoViewModel(){...});
```
---

### Boleto Bancário

##### Registra um boleto de cobrança na API do banco selecionado

```csharp
service.PAYSDKBoletoBancarioService().GerarCobranca(new PaySDKBoletoRequisicaoViewModel(){...});
```

##### Atualiza um boleto de cobrança na API do banco selecionado

```csharp
service.PAYSDKBoletoBancarioService().AtualizarCobranca(new PaySDKBoletoAtualizacaoRequisicaoViewModel(){...});
```

##### Obtem todas as cobranças registradas

```csharp
service.PAYSDKBoletoBancarioService().ObterTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0);
```

##### Executa a baixa/cancelamento de um título de cobrança no ambiente de processamento do boleto

```csharp
service.PAYSDKBoletoBancarioService().BaixarCobranca(string id);
```

##### Retorna o resultado do processamento de um registro de cobrança salvo no banco de dados da "amiPAY"

```csharp
service.PAYSDKBoletoBancarioService().ObterCobranca(string id);
```

##### Pesquisa um boleto de cobrança através no número da fatura

```csharp
service.PAYSDKBoletoBancarioService().ObterTransacaoPeloNumeroDaFatura(string idfatura);
```

##### Pesquisa e retorna o resultado do processamento de um registro de cobrança, no serviço de processamento da cobrança (API's de terceiros)

```csharp
service.PAYSDKBoletoBancarioService().ObterCobrancaAmbienteProcessamento(string id);
```

##### Obtem todas as cobranças registradas no serviço de processamento da cobrança (API's de terceiros)

```csharp
service.PAYSDKBoletoBancarioService().ObterTodasAsCobrancasAmbienteProcessamento(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoBoleto banco);
```

##### Executa o processo de conciliação de boletos pendentes, de forma síncrona

```csharp
service.PAYSDKBoletoBancarioService().ConciliarBoletosPendentesSync();
```

##### Executa o processo de conciliação de boletos pendentes, de forma assíncrona

```csharp
service.PAYSDKBoletoBancarioService().ConciliarBoletosPendentesAsync();
```

##### Gera o boleto em formato html

```csharp
service.PAYSDKBoletoBancarioService().GerarBoletoEmHtml(string id);
```

##### Gera o boleto em formato pdf

```csharp
service.PAYSDKBoletoBancarioService().GerarBoletoEmPdf(string id);
```




