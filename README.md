# 🚀 Passo a Passo: Criação de API com .NET 8, Entity Framework e Docker

Este documento serve como um guia técnico detalhado e histórico de como o projeto **MinhaApi** foi estruturado do zero. Ele inclui não apenas os comandos iniciais, mas as decisões de arquitetura e evolução do domínio (como a refatoração para o fluxo de Carrinho).

---

## 🛠️ Pré-requisitos
*   [.NET 8 SDK](https://dotnet.microsoft.com/download) instalado.
*   [Docker Desktop](https://www.docker.com/products/docker-desktop) instalado e rodando.
*   Ferramentas globais do .NET (para Scaffold e Migrations):
    ```bash
    dotnet tool install --global dotnet-ef
    dotnet tool install --global dotnet-aspnet-codegenerator
    ```

---

## 1️⃣ Inicialização do Projeto
A base do projeto foi criada com o template de Web API.

```bash
# Cria o projeto Web API
dotnet new webapi -n MinhaApi

# Entra na pasta do projeto
cd MinhaApi
```

## 2️⃣ Estrutura de Diretórios Padrão
Para manter o projeto organizado em camadas (com suporte a MVC), criamos a seguinte estrutura de pastas manuais:

```bash
mkdir Controllers
mkdir Data
mkdir DTOs
mkdir Models
mkdir Services
```
*   **Controllers:** Responsáveis por gerenciar rotas (API) e retornar Views (se necessário).
*   **Data:** Configuração do Banco de Dados (DbContext) e conectividade.
*   **DTOs (Data Transfer Objects):** Classes para formatar as entradas e saídas e esconder o esquema do banco de dados (ex: `ProdutoCarrinhoDto`, `CarrinhoResponseDto`).
*   **Models:** Entidades de domínio mapeadas diretamente para as tabelas.
*   **Services:** Onde fica encapsulada a "Regra de Negócio".
*   **Views:** Pastas criadas automaticamente pelo scaffold MVC para interfaces gráficas tradicionais.

## 3️⃣ Subindo o Banco de Dados com Docker (Infraestrutura Externa)
Decidimos deixar a infraestrutura do banco *fora* do diretório base do código (`MinhaApi`) para separar o ambiente de execução da aplicação.

Na pasta raiz (`/teste1`), criamos arquivos de variáveis de ambiente:
*   `.env` (Onde fica guardada a senha real do SA).
*   `.env.example` (Um modelo das variáveis requeridas).

Na mesma raiz, configuramos o `docker-compose.yml`:
```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: minhaapi_sqlserver
    env_file:
      - .env
    ports:
      - "1433:1433"
    volumes:
      - sqlserver-data:/var/opt/mssql
    restart: unless-stopped

volumes:
  sqlserver-data:

```
Para iniciar o banco de dados, rodamos:
```bash
docker-compose up -d
```

## 4️⃣ Entity Framework Core (ORM)
Dentro da pasta do projeto (`MinhaApi`), instalamos o EF Core para gerenciar o SQL Server via código:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

*   **Models:** Criamos entidades como `Produto`, `User` e `Carrinho`.
*   **DbContext:** Foi criado o arquivo `AppDbContext.cs` na pasta `Data`.
*   **AppSettings e Segurança (.env):** Para evitar expor a senha do banco em commits, utilizamos o pacote `DotNetEnv`:
    ```bash
    dotnet add package DotNetEnv
    ```
    O `appsettings.json` ficou com um placeholder de segurança (`Password={SA_PASSWORD}`) e, no `Program.cs`, carregamos o `.env` do diretório pai para substituir a variável em tempo de execução:
    ```csharp
    DotNetEnv.Env.Load("../.env");
    
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?.Replace("{SA_PASSWORD}", Environment.GetEnvironmentVariable("SA_PASSWORD"));
    
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
    ```

Por fim, rodamos as migrações:
```bash
dotnet ef migrations add Inicial
dotnet ef database update
```

## 5️⃣ Scaffold e Configuração Híbrida (API + MVC)
Em vez de utilizar apenas endpoints de API, utilizamos o gerador do ASP.NET para scaffolding que dá suporte a *Views*, permitindo um projeto híbrido.

No arquivo `Program.cs`, adicionamos:
```csharp
// Adiciona suporte a Controladores e Views (MVC)
builder.Services.AddControllersWithViews();

// Mapeamento padrão de rotas MVC (Acessível via Navegador)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Produtos}/{action=Index}/{id?}");
```

Comandos de scaffold utilizados (Exemplo):
```bash
dotnet aspnet-codegenerator controller -name ProdutosController -m Produto -dc AppDbContext -outDir Controllers -api
```

## 6️⃣ Evolução do Domínio: Carrinho e Lógica de Saldo
À medida que o projeto evoluiu, refatoramos o conceito genérico de `Compra` para representar um `Carrinho` de vendas real.

1.  **Refatoração de Domínio (Carrinho):** Criamos a pasta `DTOs/Carrinho` agrupando os contratos (`CarrinhoResponseDto`, `ProdutoCarrinhoDto`). A entidade base virou `Carrinho.cs`.
2.  **Serviços (Regra de Negócio):** Extraímos a lógica pesada dos Controllers para Serviços. O principal é o de manipulação de saldos (`UsuarioSaldoService.cs`).
3.  **Injeção de Dependência:** Para manter o baixo acoplamento e facilitar testes futuros, criamos a interface `IUsuarioSaldoService` e a registramos no `Program.cs`:

```csharp
builder.Services.AddScoped<IUsuarioSaldoService, UsuarioSaldoService>();
```

## 7️⃣ Configuração do Swagger
A API também tem o Swagger configurado nativamente no .NET 8. Como usamos a tag `[ApiController]` nos nossos controllers de API, eles são captados automaticamente.

Para iniciar o servidor:
```bash
dotnet run
```
Acesso para Documentação da API: `http://localhost:<porta>/swagger`
