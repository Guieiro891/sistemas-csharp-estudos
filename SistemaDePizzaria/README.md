# 🍕 Sistema de Pizzaria (C# Console + EF Core)

Projeto de estudos em C# puro simulando o fluxo de uma pizzaria: cardápio, fila, entrega, pagamento, notificação, banco SQLite e testes unitários.

## Tecnologias
- C# / .NET
- EF Core + SQLite
- xUnit
- Git

## Conceitos aplicados
- Dictionary, Queue e LINQ
- Pattern Matching (`switch`)
- Interfaces e Injeção de Dependência (`IPagamento`, `Caixa`)
- Exceções customizadas e Nullable (`??`)
- Delegates (`Action<string>`)
- EF Core CRUD (`Add`, `SaveChanges`, `FirstOrDefault`, `Remove`)
- Testes unitários com xUnit

## Como rodar
```bash
dotnet run