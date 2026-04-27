# ProductClientHub API

Um projeto de API REST desenvolvido como parte do curso introdutório de **C# com .NET** da **Rocketseat**.

## 🎯 Objetivo

Este projeto demonstra os conceitos fundamentais de desenvolvimento de APIs com ASP.NET Core, incluindo:
- Criação de controllers e endpoints REST
- Validação de dados com FluentValidation
- Tratamento de exceções customizadas
- Use Cases (padrão de arquitetura)
- Entity Framework Core para acesso a dados
- Documentação com Swagger/OpenAPI

## 🛠️ Tecnologias

- **.NET 10** - Framework base
- **C# 14.0** - Linguagem de programação
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM para acesso a dados
- **FluentValidation** - Validação de dados
- **Swashbuckle/Swagger** - Documentação de API
- **Microsoft.AspNetCore.OpenApi** - Suporte a OpenAPI

## 📋 Pré-requisitos

- **.NET 10 SDK** ou superior
- **Visual Studio 2022** ou **Visual Studio Code**
- **SQL Server** ou outro banco de dados suportado pelo Entity Framework

## 🚀 Como Executar

1. **Clone ou abra o projeto:**
   ```powershell
   cd C:\Users\joaol\source\repos\RocketSeat\ProductClientHub\
   ```

2. **Restaure as dependências:**
   ```powershell
   dotnet restore
   ```

3. **Execute as migrações do banco de dados:**
   ```powershell
   dotnet ef database update
   ```

4. **Inicie a aplicação:**
   ```powershell
   dotnet run
   ```

5. **Acesse a API:**
   - Swagger UI: `http://localhost:5001/swagger` ou `https://localhost:7296/swagger`
   - API: `http://localhost:5001` ou `https://localhost:7296`

## 📁 Estrutura do Projeto

```
ProductClientHub/
├── ProductClientHub.API/
│   ├── Controllers/              # Endpoints da API
│   │   ├── ClientController.cs
│   │   └── ProductController.cs
│   ├── UseCases/                 # Lógica de negócio
│   │   ├── Clients/
│   │   │   ├── Register/
│   │   │   ├── GetAll/
│   │   │   ├── GetById/
│   │   │   ├── Updates/
│   │   │   ├── Delete/
│   │   │   └── SharedValidator/
│   │   └── Products/
│   │       ├── Register/
│   │       ├── Delete/
│   │       └── SharedValidator/
│   ├── Entities/                 # Modelos de dados
│   │   ├── Client.cs
│   │   ├── Product.cs
│   │   └── EntityBase.cs
│   ├── Infra/                    # Infraestrutura
│   │   └── ProductClientHubDbContext.cs
│   ├── Filters/                  # Filtros customizados
│   │   └── ExceptionFilter.cs
│   ├── Program.cs                # Configuração da aplicação
│   └── launchSettings.json       # Configurações de execução
├── ProductClientHub.Comunication/
│   ├── Request/                  # DTOs de requisição
│   │   └── RequestClientJson.cs
│   │   └── RequestProductJson.cs
│   └── Response/                 # DTOs de resposta
│       ├── ResponseClientJson.cs
│       ├── ResponseShortClientJson.cs
│       ├── ResponseAllClientsJson.cs
│       ├── ResponseErrorMessagesJson.cs
│       └── ResponseAllProductsJson.cs
└── ProductClientHub.Exceptions/
    └── ExceptionsBase/           # Exceções customizadas
        ├── ProductClientHubException.cs
        ├── ErrorOnValidationException.cs
        └── NotFoundException.cs
```

## 🔌 Endpoints Principais

### Clientes

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `POST` | `/api/client` | Registrar novo cliente |
| `GET` | `/api/client` | Listar todos os clientes |
| `GET` | `/api/client/{id}` | Obter cliente por ID |
| `PUT` | `/api/client/{id}` | Atualizar cliente |
| `DELETE` | `/api/client/{id}` | Deletar cliente |

### Produtos

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `POST` | `/api/product/{clientId}` | Registrar novo produto |
| `DELETE` | `/api/product/{id}` | Deletar produto |

## ✅ Funcionalidades

### Clientes
- ✅ Criar novo cliente
- ✅ Listar todos os clientes
- ✅ Obter cliente por ID com seus produtos
- ✅ Atualizar informações do cliente
- ✅ Deletar cliente

### Produtos
- ✅ Registrar produto para um cliente
- ✅ Deletar produto
- ✅ Validação de preço e marca

### Validações
- ✅ Validação de nome (obrigatório)
- ✅ Validação de email (obrigatório e formato válido)
- ✅ Validação de preço (maior que zero)
- ✅ Tratamento de erros com mensagens customizadas

## 🔍 Padrões de Arquitetura

### Use Cases
Cada operação de negócio é encapsulada em uma classe Use Case, seguindo o padrão de separação de responsabilidades:

```csharp
public class RegisterClientUseCase
{
    public ResponseShortClientJson Execute(RequestClientJson request)
    {
        // Validação
        // Lógica de negócio
        // Persistência
        // Retorno
    }
}
```

### Validação com FluentValidation
```csharp
public class RequestClientValidator : AbstractValidator<RequestClientJson>
{
    public RequestClientValidator()
    {
        RuleFor(client => client.Name)
            .NotEmpty().WithMessage("O nome do cliente é obrigatório.");
        RuleFor(client => client.Email)
            .EmailAddress().WithMessage("O email é obrigatório e deve ser válido.");
    }
}
```

## 🎓 Conceitos Aprendidos

1. **ASP.NET Core MVC** - Arquitetura de controllers
2. **REST** - Princípios de design de API
3. **Validação de dados** - FluentValidation
4. **Tratamento de exceções** - Exceções customizadas
5. **Entity Framework Core** - Acesso a dados com ORM
6. **Injeção de dependência** - Configuração de serviços
7. **Swagger/OpenAPI** - Documentação automática
8. **DTOs** - Data Transfer Objects
9. **Use Cases** - Padrão de arquitetura
10. **Status codes HTTP** - Respostas apropriadas

## 📝 Configuração do Banco de Dados

O projeto utiliza Entity Framework Core. Para configurar o banco de dados:

1. Atualize a connection string em `ProductClientHubDbContext.cs`
2. Execute as migrações:
   ```powershell
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

## 🐛 Troubleshooting

### Erro: "Port is already in use"
Altere a porta em `launchSettings.json`:
```json
"applicationUrl": "http://localhost:5001;https://localhost:7296"
```

### Erro: "Connection refused"
Verifique se o SQL Server está rodando e a connection string está correta.

### Swagger não aparece
Certifique-se de que a aplicação está rodando em modo Development e acesse `/swagger`.

## 🤝 Contribuição

Este é um projeto de aprendizado. Sugestões e melhorias são bem-vindas!

## 📚 Recursos

- [Documentação do .NET](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [FluentValidation](https://fluentvalidation.net/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Swagger/OpenAPI](https://swagger.io/)

## 📄 Licença

Este projeto é parte do curso da Rocketseat e é fornecido para fins educacionais.

---

**Desenvolvido com ❤️ durante o curso de C# com .NET da Rocketseat**
