# ClearDay ☀️

Este é o meu primeiro projeto focado em aprofundar os fundamentos de **C#** e **.NET 10**. A ideia do ClearDay não é ser apenas mais um "to-do list", mas sim um laboratório onde apliquei conceitos de organização de código que vejo em projetos reais de backend.

### 🧠 Por que construí esse projeto?
Como estudante de TI, eu queria sair do básico de "variáveis e loops" e entender como estruturar uma aplicação de forma profissional. Algumas decisões que tomei durante o desenvolvimento:

* **Interface vs Implementação**: Usei `ITaskService` para entender como o desacoplamento facilita a manutenção do código.
* **Controle de Estado**: Em vez de usar strings soltas, usei um Enum próprio (`TodoStatus`) para garantir que o fluxo da tarefa fosse seguro e sem conflitos com tipos nativos do .NET.
* **Encapsulamento**: Apliquei `private set` nas propriedades do modelo para garantir que os dados só sejam alterados através dos métodos de negócio corretos.
* **Persistência Real**: Implementei a gravação em um arquivo `tasks.json` para que as tarefas não sumam ao fechar o terminal, praticando serialização e manipulação de arquivos.

### 🛠️ O que tem "debaixo do capô"
* **Linguagem**: C# (.NET 10).
* **Ambiente**: Desenvolvido no macOS usando o JetBrains Rider.
* **Formato de Dados**: JSON (usando `System.Text.Json`).

### 📂 Como o projeto está organizado
* `Models/`: Onde fica a lógica da entidade `TaskItem`.
* `Services/`: O "coração" do app, onde os dados são processados e salvos.
* `Interfaces/`: Os contratos que definem o que o serviço deve fazer.
* `Utils/`: Toda a interação com o usuário via terminal (Menu).

### 🚀 Como testar
Se você tiver o .NET 10 instalado, é só clonar e rodar:
`git clone https://github.com/SEU_USUARIO/clearday.git
cd clearday
dotnet run --project ClearDay.App`

---

## Sobre mim

**Juliana Suedde**

Estudante de TI

Focada em desenvolvimento backend com ecossistema .NET.

---

This project is part of my learning process and portfolio, and it will continue to evolve as I improve my skills.
