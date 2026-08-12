# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```powershell
# Build the solution
dotnet build Consumer.DiceBear.slnx

# Run the API (from project root)
dotnet run --project Consumer.DiceBear.API

# Run all tests
dotnet test Consumer.DiceBear.Teste

# Run a single test class
dotnet test Consumer.DiceBear.Teste --filter "FullyQualifiedName~AvatarControllerTests"

# Run with code coverage
dotnet test Consumer.DiceBear.Teste /p:CollectCoverage=true
```

The application runs on HTTP port 5106 / HTTPS port 7169 by default (`launchSettings.json`). Environment is `Local` by default.

## Architecture

Six-project clean architecture with strict inward dependency flow:

```
API → Servico → Integracoes → Entidades
         ↓
     Transversais (cross-cutting, usable from any layer)
```

| Project | Role |
|---|---|
| `Consumer.DiceBear.API` | Controllers, middleware, Swagger, DI bootstrap (`Program.cs`) |
| `Consumer.DiceBear.Servico` | Business logic — interfaces in `Interface/`, implementations in `Implementacao/` |
| `Consumer.DiceBear.Integracoes` | External integration with the DiceBear avatar API (`IDiceBearApi`, Flurl.Http) |
| `Consumer.DiceBear.Entidades` | Data models only: DTOs/VOs in `VOs/` |
| `Consumer.DiceBear.Transversais` | Shared helpers: ClaimsHelper, ListHelper |
| `Consumer.DiceBear.Teste` | xUnit + Moq tests, mirroring structure: `Controllers/` and `Servicos/` |

**Key constraint:** `Integracoes` must never depend on `Servico`; `Entidades` must never depend on any other layer in the solution.

The only feature in this solution is Avatar generation (`AvatarController` → `IAvatarServico` → `IDiceBearApi`). Everything else that shipped with the original template (Cognito auth, S3, SES email, Redis cache, a generic `Usuario`/`DatabaseApi` example, and a Playwright-based `Pdf` example) was removed as unused scaffolding — see git history if you need to resurrect a pattern from one of them.

## Key Patterns

### Controller
- Inherit from `MainController` (provides `CustomResponse()`, `ExceptionReturn()`)
- Route: `[Route("api/[controller]")]`
- Declare all `[ProducesResponseType]` explicitly for Swagger
- Optional attribute: `[MiddlewareLogs()]`

### Service
- Interface: `IXxxServico` in `Consumer.DiceBear.Servico/Interface/`
- Implementation: `XxxServico : IXxxServico` in `Consumer.DiceBear.Servico/Implementacao/`
- Register in `Program.cs`: `builder.Services.AddScoped<IXxxServico, XxxServico>()`
- Use `async/await` with `CancellationToken` parameters

### Tests
- One test class per controller and per service
- Naming: `NomeDoMetodo_Condicao_ResultadoEsperado` (e.g., `GetAsync_QuandoServicoRetornaAvatar_DeveRetornarFile`)
- Controller tests: mock the service, assert HTTP response type
- Service tests: mock the integration interface (`IDiceBearApi`), assert business outcomes

## Claude Code Skills

Use these slash commands in Claude Code to scaffold and maintain the project:

| Command | Effect |
|---|---|
| `/new-feature NomeDaFeature` | Creates entity, service interface + implementation, controller, DI registration, and tests |
| `/new-entity NomeDaEntidade` | Creates only the entity model |
| `/new-endpoint Controller Verbo Acao` | Adds one endpoint to an existing controller |
| `/generate-tests NomeDaFeature` | Generates unit tests for an existing feature |
| `/check-architecture` | Validates layer dependency constraints |
| `/review-code` | Reviews changed code against `CONTRIBUTING.md` patterns |
| `/safe-commit` | Full pipeline: architecture check → code review → tests → README update → commit + push |
| `/describe-commit` | Generates a Conventional Commits message, commits, and pushes |
| `/describe-pr` | Generates a PR description |
| `/update-readme` | Updates README.md based on branch changes |
| `/setup-project NomeDoProjeto` | Guides initial setup when cloning this template for a new project |

## Naming Conventions (from CONTRIBUTING.md)

- Classes, methods, properties, constants, namespaces, files: `PascalCase`
- Variables and parameters: `camelCase`
- Private fields: `_camelCase`
- Interfaces: `I` prefix (e.g., `IAvatarServico`)
- Files: `PascalCase.cs`

## Infrastructure & External Services

- **Avatars:** DiceBear public HTTP API (`https://api.dicebear.com`) — `IDiceBearApi` in `Integracoes`, consumed by `IAvatarServico`/`AvatarController`; configured via `DiceBearSettings` (appsettings)
- **Monitoring:** Application Insights (optional); Serilog structured logs to file + console
- **Rate Limiting:** IP-based; configured in `Program.cs`
- **API Gateway/Swagger:** `ApiGatewayIntegrationFilter`/`ApiGatewayDocumentFilter` add AWS API Gateway Lambda-proxy integration metadata and CORS `OPTIONS` operations to the generated OpenAPI doc; configured via the `ApiGateway` section (appsettings)

There is currently no authentication, caching, object storage, email, external database, or PDF integration wired into the app — those were template scaffolding with no real caller and were removed. Add them back deliberately (with a real caller/endpoint) if a future feature needs them.

## Configuration

Environment-specific settings use `appsettings.{Environment}.json`. The `Local` environment reads from `appsettings.Development.json`. Key sections: `ApiGateway`, `DiceBearSettings`, `CorsSettings`, `APIInfo`.

Swagger/OpenAPI UI is **disabled in production**.
