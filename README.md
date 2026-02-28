# Desafio Itau em .NET

Este projeto implementa, em ASP.NET Core, o mesmo conceito do desafio de programacao do Itau: uma API REST que recebe transacoes em memoria e devolve estatisticas calculadas sobre os ultimos 60 segundos.

## Objetivo do projeto

O sistema foi construido para praticar conceitos centrais de backend em .NET:

- criacao de API REST com ASP.NET Core
- model binding e serializacao JSON
- validacao de dados de entrada
- separacao em camadas
- injecao de dependencia
- uso de interface para desacoplar a infraestrutura
- armazenamento em memoria
- calculo de agregacoes com LINQ

## Endpoints

### `POST /transacao`

Recebe uma transacao com o formato:

```json
{
  "valor": 123.45,
  "dataHora": "2026-02-28T15:30:00-03:00"
}
```

Regras:

- `valor` e `dataHora` sao obrigatorios
- `valor` nao pode ser negativo
- `dataHora` nao pode estar no futuro

Respostas:

- `201 Created` quando a transacao e aceita
- `422 Unprocessable Entity` quando a regra de negocio falha
- `400 Bad Request` quando o JSON e invalido para o modelo

### `DELETE /transacao`

Remove todas as transacoes armazenadas em memoria.

Resposta:

- `200 OK`

### `GET /estatistica`

Calcula estatisticas das transacoes ocorridas nos ultimos 60 segundos.

Exemplo de resposta:

```json
{
  "count": 1,
  "sum": 123.45,
  "avg": 123.45,
  "min": 123.45,
  "max": 123.45
}
```

Quando nao existem transacoes nesse intervalo, todos os valores retornam `0`.

## Estrutura do projeto

### `API`

Contem a camada HTTP:

- controllers
- modelos de entrada e saida

Responsabilidade: receber a requisicao e devolver a resposta.

### `Application`

Contem a camada de aplicacao:

- casos de uso
- servicos

Responsabilidade: orquestrar o que deve acontecer em cada fluxo.

### `Domain`

Contem a regra de negocio:

- entidade `Transacao`
- classe `Estatistica`

Responsabilidade: garantir que a regra do dominio seja respeitada.

### `Infrastructure`

Contem a implementacao concreta de armazenamento em memoria:

- `ITransacaoStore`
- `TransacaoStore`

Responsabilidade: guardar e recuperar as transacoes.

## O que acontece em uma requisicao

### Fluxo do `POST /transacao`

1. O cliente envia um JSON.
2. O ASP.NET converte o JSON em `TransacaoRequest`.
3. O `TransacaoController` chama `AdicionarTransacaoUseCase`.
4. O caso de uso valida se os campos foram enviados.
5. A entidade `Transacao` valida as regras de negocio.
6. O `ITransacaoStore` armazena a transacao em memoria.
7. A API responde com `201`.

### Fluxo do `GET /estatistica`

1. O cliente chama `/estatistica`.
2. O `EstatisticaController` chama `EstatisticaService`.
3. O servico consulta o `ITransacaoStore`.
4. As transacoes sao filtradas para considerar apenas os ultimos 60 segundos.
5. O sistema calcula `count`, `sum`, `avg`, `min` e `max`.
6. A API devolve o resultado em JSON.

## Interface na infraestrutura

Foi criada a interface `ITransacaoStore` para representar o contrato do armazenamento de transacoes.

Ela define apenas o que a aplicacao precisa:

- adicionar uma transacao
- listar todas as transacoes
- limpar as transacoes

Exemplo simplificado:

```csharp
public interface ITransacaoStore
{
    void Adicionar(Transacao transacao);
    IEnumerable<Transacao> Todas();
    void Limpar();
}
```

E a implementacao concreta fica em `TransacaoStore`:

```csharp
public sealed class TransacaoStore : ITransacaoStore
{
    // implementacao em memoria
}
```

### Por que isso e importante?

Sem interface, a camada de aplicacao depende diretamente da classe concreta `TransacaoStore`.

Com interface:

- a camada de aplicacao depende de uma abstracao
- a implementacao pode ser trocada com menos impacto
- fica mais facil testar
- o codigo fica mais desacoplado

Em termos simples:

- interface = "o que precisa ser feito"
- classe concreta = "como isso e feito"

No projeto, os casos de uso e servicos agora dependem de `ITransacaoStore`, e o `program.cs` diz ao ASP.NET que a implementacao real sera `TransacaoStore`.

## Injecao de dependencia

No `program.cs`, a linha abaixo registra a interface com sua implementacao:

```csharp
builder.Services.AddSingleton<ITransacaoStore, TransacaoStore>();
```

Isso significa:

- quando alguem pedir `ITransacaoStore`
- o container de DI entrega `TransacaoStore`
- a mesma instancia sera reutilizada durante toda a vida da aplicacao

Foi usado `Singleton` porque os dados ficam em memoria e precisam sobreviver entre varias requisicoes.

## Como executar

Na raiz do projeto:

```bash
dotnet build
dotnet run
```

Por padrao, a API sobe em uma porta local definida pelo ASP.NET. Se quiser fixar uma porta:

```bash
dotnet run --urls http://localhost:5000
```

## Como testar rapidamente

### Criar transacao

```http
POST http://localhost:5000/transacao
Content-Type: application/json

{
  "valor": 100.50,
  "dataHora": "2026-02-28T15:30:00-03:00"
}
```

### Consultar estatisticas

```http
GET http://localhost:5000/estatistica
```

### Limpar transacoes

```http
DELETE http://localhost:5000/transacao
```

## Conceitos de .NET e C#

- `.NET` e a plataforma que compila e executa a aplicacao.
- `C#` e a linguagem usada para escrever o codigo.
- `ASP.NET Core` e o framework web usado para expor endpoints HTTP.
- `Dependency Injection` e o mecanismo que entrega dependencias prontas para controllers e servicos.
- `LINQ` e o conjunto de operacoes usado para filtrar e agregar colecoes.
- `DateTimeOffset` e o tipo mais adequado para trabalhar com data/hora com fuso em APIs.

## Proximos passos sugeridos

- adicionar testes automatizados
- criar um arquivo `requests.http`
- expor Swagger ou OpenAPI
- permitir configurar a janela de tempo alem de 60 segundos
