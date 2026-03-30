# AtendenteVirtual

Projeto desenvolvido em **C# com .NET 9** para simular um **atendente virtual de suporte técnico em console**, com integração com **IA**, coleta de perguntas do usuário e exportação do atendimento em **JSON** ou **XML**.

O objetivo deste projeto é praticar conceitos de organização em camadas simples, consumo de IA para geração de respostas, serialização de dados e estruturação de aplicações de console.

---

## Sobre o projeto

O **AtendenteVirtual** foi criado como projeto de estudo prático para reforçar conhecimentos em:

- C#
- .NET 9
- Console Application
- Integração com IA
- Serialização em JSON
- Serialização em XML
- Organização em pastas
- Separação de responsabilidades

A aplicação foi organizada com divisão simples e didática em:

- **Controllers** → responsável pela entrada de dados e fluxo do atendimento
- **Entites** → responsável pela estrutura do modelo
- **Interfaces** → contrato do repositório
- **Repositories** → persistência dos atendimentos em arquivo
- **Services** → integração com a IA

---

## Funcionalidades atuais

- Atendimento via console
- Entrada do nome do usuário
- Entrada da pergunta do usuário
- Geração de resposta com IA
- Exportação do atendimento em XML
- Exportação do atendimento em JSON
- Estrutura separada por camadas simples

---

## Estrutura do projeto

```bash
AtendenteVirtual/
├── Controllers/
│   └── AtendimentoController.cs
├── Entites/
│   └── Atendimento.cs
├── Interfaces/
│   └── IAtendimentoRepository.cs
├── Repositories/
│   ├── AtendimentoRepositoryJson.cs
│   └── AtendimentoRepositoryXml.cs
├── Services/
│   └── AtendimentoSevice.cs
├── Program.cs
└── AtendenteVirtual.csproj
