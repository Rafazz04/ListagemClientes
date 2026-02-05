# 📋 Listagem de Clientes – API .NET

API REST simples para **cadastro e listagem de clientes**, desenvolvida em **ASP.NET Core**, como solução para o desafio prático proposto.

O foco do projeto é clareza, simplicidade, boas práticas e aderência ao escopo solicitado — sem complexidade desnecessária.

---

## 🚀 Tecnologias Utilizadas

- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **FluentValidation**
- **Swagger / OpenAPI**
- **EF Core CLI (Migrations)**

---

## 📐 Arquitetura e Organização

O projeto segue uma estrutura simples e objetiva:

- **Controllers** → expõem os endpoints HTTP
- **Services** → concentram regras de negócio
- **Models** → entidades e DTOs
- **Context** → `DbContext` e configurações do EF Core
- **Validations** → validações com FluentValidation

Sem uso de DDD ou arquiteturas complexas, conforme o escopo do desafio.

---

## 🗄️ Migrations e Banco de Dados

O projeto utiliza **Entity Framework Core Migrations** para versionamento do schema do banco de dados.

### ➕ Criar a migration inicial

Execute o comando abaixo na pasta do projeto:

```bash
dotnet ef update database