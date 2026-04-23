# API Escola 🏫

Uma API RESTful desenvolvida em **ASP.NET Core** para o gerenciamento de registros escolares (Alunos/Salas). O projeto foi construído focando em boas práticas de engenharia de software, utilizando o **Padrão Repository** e o **Entity Framework Core** para comunicação com o banco de dados.

## 🚀 Tecnologias Utilizadas

* **C# / .NET** (ASP.NET Core Web API)
* **Entity Framework Core** (ORM para mapeamento de banco de dados)
* **Swagger / OpenAPI** (Documentação da API)
* **Arquitetura em Camadas** (Controllers, Services, Repositories)

## ⚙️ Arquitetura e Padrões

O projeto foi dividido para manter a responsabilidade única e facilitar a manutenção:
* **Controllers:** Responsáveis apenas por receber as requisições HTTP, validar as entradas (Model State) e retornar as respostas HTTP corretas (Status Codes 200, 201, 204, 400, 404, 500).
* **Services:** Contêm a lógica de negócio da aplicação.
* **Repositories:** Lidam exclusivamente com o acesso aos dados via `AppDbContext`, isolando as consultas ao banco de dados (`Entity Framework`).

## 🛠️ Como executar o projeto

### Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/download) instalado na sua máquina.
* Uma IDE como Visual Studio 2022 ou Visual Studio Code.
* Configurar a string de conexão no arquivo `appsettings.json`.
