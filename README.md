# clearday

Esse é um aplicativo de console em C# / .NET 10 para organizar tarefas, feito como parte do meu processo de aprendizado.

## Por que fiz esse projeto?

Como estudante de TI, eu queria entender melhor como estruturar um projeto real além dos fundamentos básicos de C#.  
Usei esse app para praticar organização de código, responsabilidades claras e padrões simples que aparecem em backend profissionais.

## O que ele faz hoje

- Permite criar, listar e gerenciar tarefas pelo terminal
- Armazena as tarefas num arquivo `tasks.json` para persistir entre execuções
- Usa enum para controlar o estado das tarefas de forma segura (evitando strings soltas)

## Como funciona

O app separa claramente as partes do código:

- **Interfaces** definem contratos
- **Services** implementam a lógica de negócio
- **Models** representam entidades como `TaskItem`
- **Utils** cuidam da interação com o usuário no terminal

Isso deixa o código mais fácil de manter e evoluir.

## O que ainda quero melhorar

- Refinar a experiência no terminal
- Adicionar testes automatizados
- Evoluir essa estrutura para uma API no futuro

## Tecnologias usadas

- C#
- .NET 10
- JSON (System.Text.Json)

## Como testar

Com .NET 10 instalado:

```bash
git clone https://github.com/juhsuedde/clearday.git
cd clearday
dotnet run --project ClearDay.App
```
