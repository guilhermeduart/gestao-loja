# Plataforma de Gestão de Loja e E-Commerce (.NET)

Solução full-stack desenvolvida em **C# / .NET** composta por uma API RESTful, portal de administração (Backoffice), aplicação web pública e aplicação híbrida com partilha de componentes UI.

## Arquitetura da Solução

* **`APIRestFull`**: API RESTful em ASP.NET Core responsável pela lógica de negócio, autenticação/autorização e comunicação com a base de dados.
* **`GestaoLoja`**: Aplicação web de Backoffice para administração de produtos, categorias, encomendas e utilizadores.
* **`WebApp`**: Interface web voltada para o cliente final (catálogo, carrinho e gestão de compras).
* **`HybridApp`**: Aplicação multiplataforma (.NET MAUI Blazor Hybrid) que consome a API REST.
* **`RCL` (Razor Class Library)**: Biblioteca de componentes Razor partilhados entre a `WebApp` e a `HybridApp` para maximizar a reutilização de código.

## Demonstração
*(Arrasta para aqui 2 ou 3 capturas de ecrã do projeto a correr no browser/Visual Studio)*

## Tecnologias Utilizadas
* **Backend:** C#, ASP.NET Core Web API, Entity Framework Core
* **Frontend & Mobile:** Blazor, Razor Class Library (RCL), .NET MAUI Hybrid, HTML5, CSS3
* **Base de Dados:** SQL Server / LocalDB
* **Ferramentas:** Visual Studio, Swagger / OpenAPI, Git

## Como Executar
1. Clonar o repositório:
   ```bash
   git clone [https://github.com/guilhermeduart/gestao-loja.git](https://github.com/guilhermeduart/gestao-loja.git)
