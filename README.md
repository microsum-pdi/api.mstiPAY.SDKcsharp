# Introdução 

PAY-SDK é uma ferramenta projetada para facilitar a integração e interação com a API de pagamento AMI-PAY. Com ela você será capaz de gerar link de pagamentos, consultar status, atualizar, utilizar de variadas formas de pagamento e muito mais.

# Como começar

A seguir listarei os passos necessários para utilizar o SDK.

1.	Configurar dados de ambiente.
2.	Criar instância do serviço.
3.  Consumindo alguma rota do serviço.
4.	Verificando se API está funcionando.

## Configurar dados de ambiente

Para utilizar os recursos que a API disponibiliza, primeiro deve ser feito a configuração dos dados de conexão.

<strong>TOKEN: </strong> Aqui deve ser informado o token que será utilizado para autenticar sua requsição. Se não for setado um token válido, a API negará sua requisição, retornando o StatusCode - 401 (Não autorizado).
<strong>URL: </strong> Aqui deve ser informado a URL de para conectar-se a API. <strong>Exemplo: </strong> https://<domínio>/PAY/api.mstiPAY

```csharp

var configAmbiente = new PaySDKConfigAmbiente(TOKEN, URL);
```

Agora temos um objeto de configuração para comunicar com a API-PAY. Próximo passo precisamos informar este objeto no construtor do serviço do SDK.

## Criar instância do serviço

O serviço do SDK é o meio na qual você poderá se comunicar com a API-PAY. O SDK fornece por meio das instâncias, facilidades para você consumir os recursos da API-PAY de forma muito simples, onde é necessário apenas chamar as funções correspondentes à rota desejada, bastando apenas atender aos argumentos solicitados.

```csharp
var service = new PaySDKService(configAmbiente);
```

Observando o exemplo acima, nota-se que foi passado como argumento uma variável chamada <strong>"configAmbiente"</strong>, Nele está contido todos os dados necessários para se autenticar e manter a conexão com a API-PAY. 

Feito este processo, você está pronto para utilizar todos os recursos disponíveis pelo SDK.

## Consumindo alguma rota do serviço

Agora vamos consumir alguma rota do serviço para entender como funciona a interação da sua aplicação com o SDK.

<strong>Atenção: </strong> Todas as operações feitas com o SDK são assincronas, então deve-se ter bastante cuidado em utilizar async/await corretamente para evitar bugs e comportamentos inesperados.

```csharp

// # Cria um objeto com as configurações necessários para comunicação com a API-PAY.
var configAmbiente = new PaySDKConfigAmbiente(TOKEN, URL);

// # Cria uma instância do serviço do SDK.
var service = new PaySDKService(configAmbiente);

// # Utiliza o serviço do SDK para consultar as configurações de ambiente presente na API-PAY.
var retorno = await service.PAYSDKConfiguracoesAmbienteService().GetConfiguracoes();

// # Valida se foi uma operação bem sucedida.
if(retorno.IsSuccessStatusCode())
{
    // # Executa algum trabalho em cima dos dados recebidos. 
}

```

Exemplo de retorno esperado:

```json
"UrlNotificacaoQuitacao": "http://192.168.1.250:8080/msti.newpro.WSSecurity/api/gruposempresariais/estabelecimentos/Faturas/webhook",
"ConfigCartaoOnlineCielo_API_3_0": {
	"$id": "3",
	"MerchantId": "4677aec3-9703-4e4e-a5a1-5ea0a23b282c",
	"MerchantKey": "HYXVNJZMBIQDHCYVTDKYTXISIWEWGAGRWRDGBQLY"
},
"ConfigAPIBancoDoBrasil": {
	"$id": "4",
	"NumeroConvenio": "3128557",
	"NumeroCarteira": "17",
	"NumeroVariacaoCarteira": "35",
	"CodigoModalidade": "1",
	"Agencia": "452",
	"Conta": "123873",
	"Homologacao": {
	  "$id": "5",
	  "Application_key": "835f0bce1b8a7dbaf5a6e55a0ddea4ad",
	  "Client_id": "eyJpZCI6ImY3ZCIsImNvZGlnb1B1YmxpY2Fkb3IiOjAsImNvZGlnb1NvZnR3YXJlIjo3NTAwMiwic2VxdWVuY2lhbEluc3RhbGFjYW8iOjF9",
	  "Client_secret": "eyJpZCI6ImI2OTJmZTEtY2Q1MC00YWRlLThmYjAtNTMxZDkwNTAzZDM3MDAiLCJjb2RpZ29QdWJsaWNhZG9yIjowLCJjb2RpZ29Tb2Z0d2FyZSI6NzUwMDIsInNlcXVlbmNpYWxJbnN0YWxhY2FvIjoxLCJzZXF1ZW5jaWFsQ3JlZGVuY2lhbCI6MSwiYW1iaWVudGUiOiJob21vbG9nYWNhbyIsImlhdCI6MTY5NTgxODM4MzM0N30",
	  "NumeroProximaCobranca": 3200000299
	}
}
```

O exemplo acima é apenas o json que enviado pela API, o próprio serviço do SDK converte este JSON em objeto PayResultVM pronto para ser consumido pelo sua aplicação. 

Vale ressaltar que, mesmo que o status code não venha OK, é importante verificar as mensagens anexadas, pois elas indicam o possível erro que está contecendo.

## Verificando se API está funcionando

A situações onde desejamos saber se API está funcionando. Para solucionar este problema, está disponível no SDK um serviço para consultar os status da API, sendo ele o HealthCheck.

```csharp
// # Cria um objeto com as configurações necessários para comunicação com a API-PAY.
var configAmbiente = new PaySDKConfigAmbiente(TOKEN, URL);

// # Cria uma instância do serviço do SDK.
var service = new PaySDKService(configAmbiente);

// # Executa requisição para API, verificando o status de funcionamento da da mesma.
var retorno = await service.PAYSDKStatusServicoService().HealthCheck();

// # Valida se foi uma operação bem sucedida.
if(retorno.IsSuccessStatusCode())
{
    // # Executa algum trabalho em cima dos dados recebidos. 
}
```
Quando não for possível comunicar-se com a API idenpendente do que ocorrido, retornará o Status Code 503 (Serviço indisponível) e a mesagem "Falha ao comunicar-se com a API".
