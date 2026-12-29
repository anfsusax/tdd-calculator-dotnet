# TDD Calculator .NET

Projeto de estudo de **Test-Driven Development (TDD)** com C# e .NET 8. O desafio foi implementado com uma calculadora simples, testes unitários com xUnit e cobertura mínima configurada em **80%**.

## Funcionalidades

- Adição
- Subtração
- Multiplicação
- Divisão com validação de divisor zero
- Cálculo de porcentagem
- Histórico das operações
- Limpeza do histórico

## Tecnologias

- .NET 8
- C#
- xUnit
- coverlet
- GitHub Actions

## Como executar

```powershell
dotnet restore
dotnet test
```

## Cobertura de testes

Executar os testes e exigir pelo menos 80% de cobertura:

```powershell
dotnet test TddCalculator.slnx /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:ThresholdStat=total
```

## Estrutura

- `TddCalculator/`: implementação da calculadora
- `TddCalculator.Tests/`: testes unitários
- `.github/workflows/dotnet.yml`: build e validação automática no GitHub
