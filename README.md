# menssageria

Projeto de estudo em **.NET 8** com **RabbitMQ**.

## O que faz

- Expõe uma API ASP.NET Core.
- Recebe pedidos em `POST /api/orders/receive`.
- Publica o pedido na fila `orders`.
- Consome mensagens da fila e processa o pedido em background.

## Tecnologias

- .NET 8
- ASP.NET Core Web API
- RabbitMQ.Client
- Swagger

## Pré-requisitos

- .NET 8 SDK
- RabbitMQ rodando localmente em `localhost`

## Como executar

```bash
dotnet restore
dotnet run
```

O Swagger fica disponível no ambiente de desenvolvimento.

## Endpoint principal

`POST /api/orders/receive`

Exemplo de payload:

```json
{
  "title": "Pedido teste",
  "status": false,
  "userId": 1,
  "created": "2026-08-25T12:00:00"
}
```

## Observação

A aplicação usa RabbitMQ local com usuário e senha padrão `guest/guest`.
