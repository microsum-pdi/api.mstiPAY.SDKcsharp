### Introdução 

PAY-SDK é uma ferramenta projetada para facilitar a integração e interação com a API de pagamento AMI-PAY. Com ela você poderá gerar cobranças, consultar status, atualizar configurações, trabalhar com Pix, TEF, extratos bancários, boletos e transações com cartões online.

### Overview

A seguir estão os serviços disponíveis pelo SDK.

- Status do serviço
- Acessórios de pagamento (links, débitos e faturas)
- Cartão Online - Crédito
- Cartão Online - Débito
- Boleto Bancário (cobrança)
- PIX
- Extrato Bancário
- TEF
- Boletos de pagamento

---

### Como configurar o SDK

#### Criando instância de ambiente

Para utilizar os recursos que a API disponibiliza, primeiro configure os dados de conexão.

<strong>TOKEN:</strong> token usado para autenticar a requisição. Se não for setado um token válido, a API retornará 401 (Não autorizado).
<strong>URL:</strong> URL para conectar-se à API. <strong>Exemplo:</strong> https://<domínio>/PAY/api.mstiPAY

```csharp
var configAmbiente = new PaySDKConfigAmbiente(TOKEN, URL);
```

Agora temos um objeto de configuração para comunicar com a API-PAY. Em seguida, informe este objeto no construtor do serviço do SDK.

#### Criar instância do serviço

O serviço principal do SDK fornece acesso aos serviços mais usados.

```csharp
var service = new PaySDKService(configAmbiente);
```

> Atenção: `PaySDKService` expõe os serviços principais. Para `PaySDKExtratoBancarioService`, `PaySDKTEFService` e `PaySDKBoletoPagamentoService`, instancie diretamente com `configAmbiente`.

---

### Serviços principais

#### Acessórios

##### Gera uma lista de links de pagamento (Fatura)

```csharp
service.PAYSDKAcessoriosService().GerarCobranca(new List<PaySDKDadosPagamentoViewModel>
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
            Descricao  = "Fatura gerada automaticamente via tests de SDK.",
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
service.PAYSDKAcessoriosService().ObterPagamentoPelaChaveDePagamento("ChavePagamento");
```

##### Retorna o pagamento através do id da fatura

```csharp
service.PAYSDKAcessoriosService().ObterPagamentoPeloIdDaFatura("IdFatura");
```

##### Retorna o link administrativo do checkout

```csharp
service.PAYSDKAcessoriosService().ObterLinkAdministrativo();
```

---

#### Configurações do Ambiente

##### Retorna as configurações do ambiente da empresa

```csharp
service.PAYSDKConfiguracoesAmbienteService().GetConfiguracoes();
```

##### Atualiza as configurações do ambiente da empresa

```csharp
service.PAYSDKConfiguracoesAmbienteService().AtualizaConfiguracoes(new PaySDKConfiguracoesViewModel(){...});
```

---

#### Status de serviço

##### Verifica se a API está funcionando

```csharp
service.PAYSDKStatusServicoService().HealthCheck();
```

---

#### Cartão Online - Débito

##### Solicita uma transação via cartão de débito online

```csharp
service.PAYSDKCartaoOnlineDebitoService().CriarTransacaoDebito(new PaySDKTransacaoCartaoOnlineRequisicaoViewModel(){...});
```

##### Obtém todas as transações efetuadas

```csharp
service.PAYSDKCartaoOnlineDebitoService().GetAll();
```

##### Retorna o resultado de uma transação salva no banco de dados da "amiPAY"

```csharp
service.PAYSDKCartaoOnlineDebitoService().ObterTransacao("ID");
```

##### Pesquisa uma transação pelo número da fatura

```csharp
service.PAYSDKCartaoOnlineDebitoService().ObterTransacaoPeloNumeroDaFatura("IdFatura");
```

##### Pesquisa a transação no ambiente de processamento

```csharp
service.PAYSDKCartaoOnlineDebitoService().PesquisaTransacaoAmbienteProcessamento("ID");
```

---

#### Cartão Online - Crédito

##### Solicita uma transação via cartão de crédito online

```csharp
service.PAYSDKCartaoOnlineCreditoService().CriarTransacaoCredito(new PaySDKTransacaoCartaoOnlineRequisicaoViewModel(){...});
```

##### Obtém todas as transações efetuadas

```csharp
service.PAYSDKCartaoOnlineCreditoService().GetAll();
```

##### Captura o valor de uma transação

```csharp
service.PAYSDKCartaoOnlineCreditoService().CapturarTransacao("ID");
```

##### Retorna o resultado de uma transação salva no banco de dados da "amiPAY"

```csharp
service.PAYSDKCartaoOnlineCreditoService().ObterTransacao("ID");
```

##### Pesquisa uma transação pelo número da fatura

```csharp
service.PAYSDKCartaoOnlineCreditoService().ObterTransacaoPeloNumeroDaFatura("IdFatura");
```

##### Pesquisa a transação no ambiente de processamento

```csharp
service.PAYSDKCartaoOnlineCreditoService().PesquisaTransacaoAmbienteProcessamento("ID");
```

##### Cancela uma transação

```csharp
service.PAYSDKCartaoOnlineCreditoService().CancelarTransacao("ID");
```

##### Tokeniza um cartão

```csharp
service.PAYSDKCartaoOnlineCreditoService().TokenizarCartao(new PaySDKTokenizarCartaoCreditoViewModel(){...});
```

---

#### Boleto Bancário

##### Registra um boleto de cobrança na API do banco selecionado

```csharp
service.PAYSDKBoletoCobrancaService().GerarCobranca(new PaySDKBoletoRequisicaoViewModel(){...});
```

##### Atualiza um boleto de cobrança na API do banco selecionado

```csharp
service.PAYSDKBoletoCobrancaService().AtualizarCobranca(new PaySDKBoletoAtualizacaoRequisicaoViewModel(){...});
```

##### Obtém todas as cobranças registradas

```csharp
service.PAYSDKBoletoCobrancaService().ObterTodasAsCobrancas(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, int limite = 100, int intervalo = 0);
```

##### Baixa ou cancela um título de cobrança no ambiente de processamento do boleto

```csharp
service.PAYSDKBoletoCobrancaService().BaixarCobranca("id");
```

##### Retorna o resultado de um registro de cobrança salvo no banco de dados da "amiPAY"

```csharp
service.PAYSDKBoletoCobrancaService().ObterCobranca("id");
```

##### Pesquisa um boleto pelo número da fatura

```csharp
service.PAYSDKBoletoCobrancaService().ObterTransacaoPeloNumeroDaFatura("idfatura");
```

##### Retorna a cobrança processada pela integradora

```csharp
service.PAYSDKBoletoCobrancaService().ObterCobrancaAmbienteProcessamento("id");
```

##### Obtém todas as cobranças no ambiente de processamento da integradora

```csharp
service.PAYSDKBoletoCobrancaService().ObterTodasAsCobrancasAmbienteProcessamento(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoBoletoCobranca? situacao, EPaySDKBancoIntegrador banco);
```

##### Concilia boletos pendentes de forma síncrona

```csharp
service.PAYSDKBoletoCobrancaService().ConciliarBoletosPendentesSync();
```

##### Concilia boletos pendentes de forma assíncrona

```csharp
service.PAYSDKBoletoCobrancaService().ConciliarBoletosPendentesAsync();
```

##### Gera o boleto em HTML

```csharp
service.PAYSDKBoletoCobrancaService().GerarBoletoEmHtml("id");
```

##### Gera o boleto em PDF

```csharp
service.PAYSDKBoletoCobrancaService().GerarBoletoEmPdf("id");
```

---

#### PIX

##### Registra uma transação Pix imediata

```csharp
service.PAYSDKPixService().GerarCobrancaImediata(new PaySDKPixImediatoCriarTransacaoVM(){...});
```

##### Registra uma transação Pix com vencimento

```csharp
service.PAYSDKPixService().GerarCobrancaComVencimento(new PaySDKPixVencimentoCriarTransacaoVM(){...});
```

##### Baixa/cancela uma transação Pix

```csharp
service.PAYSDKPixService().BaixarCobranca("idTransacao");
```

##### Retorna uma transação Pix

```csharp
service.PAYSDKPixService().ObterTransacao("idTransacao");
```

##### Pesquisa Pix pelo número da fatura

```csharp
service.PAYSDKPixService().ObterTransacaoPeloNumeroDaFatura("IdFatura");
```

##### Obtém todas as transações Pix

```csharp
service.PAYSDKPixService().ObterTodasAsTransacoes(EPaySDKTipoAmbiente? ambiente, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKTipoTransacaoPIX? tipoTransacao, int limit = 100, int skip = 0);
```

##### Retorna uma transação Pix no ambiente de processamento da integradora

```csharp
service.PAYSDKPixService().ObterTransacaoAmbienteProcessamento("idTransacao");
```

##### Obtém transações Pix no ambiente de processamento da integradora

```csharp
service.PAYSDKPixService().ObterTodasAsTransacoesAmbienteProcessamento(EPaySDKTipoAmbiente ambiente, EPaySDKTipoTransacaoPIX tipoTransacao, EPaySDKSituacaoTransacaoPIX? situacao, EPaySDKBancoIntegrador banco, DateTime dataInicio, DateTime dataFim);
```

##### Retorna o QR Code da transação Pix em Base64

```csharp
service.PAYSDKPixService().ObterQRCodePix("idTransacao");
```

---

### Serviços adicionais do projeto

#### Extrato Bancário

```csharp
var extratoService = new PaySDKExtratoBancarioService(configAmbiente);
extratoService.ObterExtratoBancario(new PaySDKExtratoBancarioFiltroVM { ... });
```

#### TEF

```csharp
var tefService = new PaySDKTEFService(configAmbiente);
tefService.ObterTransacao("id");
tefService.ObterTransacaoPeloNumeroDaFatura("IdFatura");
tefService.ObterTodasAsTransacoes(new PaySDKFiltroTEFVM { ... });
```

#### Boletos de Pagamento

```csharp
var boletoPagamentoService = new PaySDKBoletoPagamentoService(configAmbiente);
boletoPagamentoService.ObterPagamentos(new PaySDKBoletoPagamentoFiltroVM { ... });
```





