# FullStackApi

API REST simples em .NET 8 (ASP.NET Core) com autenticação JWT.

## Descrição

Este projeto implementa uma API REST para cadastro e autenticação de usuários, utilizando:
- ASP.NET Core (.NET 8)
- Entity Framework Core
- Autenticação JWT
- Hash de senha com BCrypt

### Endpoints

- `POST /usuarios`: Criação de usuário (senha é armazenada com hash usando BCrypt)
- `POST /login`: Login e geração de token JWT
- `GET /usuarios/{id}`: Consulta usuário por ID

## Tecnologias Utilizadas

- **ASP.NET Core 8**: Framework principal para construção da API.
- **Entity Framework Core**: ORM para persistência de dados.
- **JWT (Json Web Token)**: Autenticação segura.
- **BCrypt.Net**: Hash de senha.
- **Swagger**: Documentação automática dos endpoints.

## Instalação e Execução

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server ou outro banco compatível (ajuste a connection string conforme necessário)

### Passos

1. **Clone o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd FullStackApi
   ```

2. **Instale os pacotes necessários**
   ```powershell
   dotnet add package Microsoft.EntityFrameworkCore
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.2
   dotnet add package BCrypt.Net-Next
   ```

3. **Configure a chave JWT**
   - No arquivo `appsettings.json`, defina uma chave com pelo menos 32 caracteres:
     ```json
     "Jwt": {
       "Key": "sua-chave-super-secreta-com-32-caracteres!",
       "Issuer": "FullStackApi"
     }
     ```

4. **Crie e atualize o banco de dados**
   ```powershell
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Execute o projeto**
   ```powershell
   dotnet run
   ```

6. **Acesse a documentação Swagger**
   - Normalmente disponível em: `http://localhost:<porta>/swagger`

## Exemplos de Requisições

### Cadastro de Usuário

```http
POST /usuarios
Content-Type: application/json

{
  "nome": "João",
  "email": "joao@email.com",
  "senha": "minhaSenha123"
}
```

### Login

```http
POST /login
Content-Type: application/json

{
  "email": "joao@email.com",
  "senha": "minhaSenha123"
}
```

Resposta:
```json
{
  "token": "<jwt-token>"
}
```

## Observações

- As senhas são armazenadas com hash usando BCrypt para maior segurança.
- O token JWT é necessário para acessar endpoints protegidos (caso adicione proteção).
- O projeto está pronto para expansão, podendo adicionar novos endpoints e regras de negócio.

## Autor

Projeto desenvolvido por João Bagvanji Júnior.
