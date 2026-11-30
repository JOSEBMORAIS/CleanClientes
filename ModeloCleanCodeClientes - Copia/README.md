# Modelo Clean Architecture - API de Clientes

Exemplo didático de uma API Minimal API em C# com separação de responsabilidades.

## Estrutura

- `Clientes.Domain`: entidade e regras essenciais do negócio.
- `Clientes.Application`: casos de uso e contratos (interfaces) necessários pela aplicação.
- `Clientes.Infrastructure`: Entity Framework Core, SQL Server e implementação dos repositórios.
- `Clientes.Api`: HTTP, endpoints e composição das dependências.
- `Clientes.Tests`: testes unitários do caso de uso.

## Requisitos

- .NET SDK 9.0 instalado.
- Visual Studio 2022 17.12 ou superior.
- SQL Server local ou uma instância acessível.

> Atenção: o suporte do .NET 9 termina em 10/11/2026. Para um projeto novo de longo prazo, prefira .NET 10 LTS com Visual Studio 2026. Este exemplo está em `net9.0` para compatibilidade com Visual Studio 2022.

## Abrir e executar

1. Abra `CleanClientes.sln` no Visual Studio.
2. Confira a connection string em `src/Clientes.Api/appsettings.json`.
3. No Gerenciador de Soluções, defina `Clientes.Api` como projeto de inicialização.
4. Crie a migration e o banco conforme os comandos abaixo.
5. Execute a API.

## Criar o banco com EF Core

No terminal, na pasta que contém `CleanClientes.sln`:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.22

dotnet ef migrations add InitialCreate `
  --project src/Clientes.Infrastructure `
  --startup-project src/Clientes.Api `
  --output-dir Persistence/Migrations

dotnet ef database update `
  --project src/Clientes.Infrastructure `
  --startup-project src/Clientes.Api
```

Se a ferramenta `dotnet-ef` já estiver instalada, atualize-a em vez de instalar novamente:

```powershell
dotnet tool update --global dotnet-ef --version 9.0.22
```

## Testes

```powershell
dotnet test
```

## Testar o endpoint

Com a API em execução, envie um `POST` para `/clientes` com este JSON:

```json
{
  "nome": "Ana Silva",
  "email": "ana@exemplo.com"
}
```

Em ambiente Development, o documento OpenAPI fica disponível em `/openapi/v1.json`.

## Por que esta estrutura é Clean Architecture?

- O Domínio não conhece API, banco ou Entity Framework.
- A Aplicação conhece o Domínio e depende de interfaces, não da implementação do banco.
- A Infraestrutura implementa as interfaces definidas pela Aplicação.
- A API apenas recebe HTTP, chama o caso de uso e traduz o resultado em resposta HTTP.
- O caso de uso pode ser testado sem subir API ou SQL Server.

## Próximos passos

Aplique o mesmo padrão para `ObterCliente`, `ListarClientes`, `AtualizarCliente` e `ExcluirCliente`. Evite criar repositórios genéricos sem necessidade: prefira contratos específicos para o que cada caso de uso realmente precisa.
