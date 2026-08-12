<div align="center">

# Consumer.DiceBear

API REST em **.NET 10** que consome a [API pública do DiceBear](https://www.dicebear.com/how-to-use/http-api/) para gerar avatares determinísticos (SVG, PNG, JPG, WebP, AVIF) a partir de uma *seed*, construída em Clean Architecture com 6 camadas.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![OpenAPI](https://img.shields.io/badge/OpenAPI-Swagger-85EA2D?logo=swagger&logoColor=white)](https://swagger.io/)
[![DiceBear API](https://img.shields.io/badge/DiceBear%20API-10.x-ff5c8d)](https://www.dicebear.com/how-to-use/http-api/)
[![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)](Consumer.DiceBear.API/Dockerfile)
[![xUnit](https://img.shields.io/badge/tests-11%20passing-brightgreen?logo=xunit&logoColor=white)](Consumer.DiceBear.Teste)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

</div>

---

## Índice

- [Sobre o projeto](#sobre-o-projeto)
- [Funcionalidades](#funcionalidades)
- [Arquitetura](#arquitetura)
- [Tecnologias](#tecnologias)
- [Como executar](#como-executar)
  - [Pré-requisitos](#pré-requisitos)
  - [Localmente](#localmente)
  - [Com Docker](#com-docker)
- [Endpoints da API](#endpoints-da-api)
- [Configuração](#configuração)
- [Testes](#testes)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Contribuindo](#contribuindo)
- [Licença](#licença)

## Sobre o projeto

O **Consumer.DiceBear** expõe uma API REST que atua como *façade* para a [API HTTP do DiceBear](https://www.dicebear.com/how-to-use/http-api/), permitindo gerar avatares únicos e determinísticos (a mesma *seed* sempre retorna o mesmo avatar) em qualquer um dos estilos oficiais do DiceBear, sem que o consumidor precise conhecer a API externa.

## Funcionalidades

- 🎨 **Geração de avatares** em 52 estilos oficiais do DiceBear, nos formatos SVG, PNG, JPG, WebP e AVIF
- 📋 **Listagem de estilos** disponíveis diretamente da API do DiceBear
- 🌐 **Localização** de mensagens em pt-BR/en via `Accept-Language`
- 🚦 **Rate limiting** por IP configurável
- 📘 **Swagger/OpenAPI** com metadados prontos para publicação via AWS API Gateway
- 🧪 **Cobertura de testes** unitários (xUnit + Moq) para controller e serviço

## Arquitetura

Clean Architecture em 6 projetos, com fluxo de dependência estritamente unidirecional:

```
Consumer.DiceBear.API → Consumer.DiceBear.Servico → Consumer.DiceBear.Integracoes → Consumer.DiceBear.Entidades
                                  ↓
                     Consumer.DiceBear.Transversais (cross-cutting, usável por qualquer camada)
```

| Projeto | Responsabilidade |
|---|---|
| `Consumer.DiceBear.API` | Controllers, middlewares, Swagger, bootstrap de DI (`Program.cs`) |
| `Consumer.DiceBear.Servico` | Regras de negócio — interfaces em `Interface/`, implementações em `Implementacao/` |
| `Consumer.DiceBear.Integracoes` | Integração externa com a API do DiceBear (`IDiceBearApi`, via Flurl.Http) |
| `Consumer.DiceBear.Entidades` | Modelos de dados: DTOs/VOs em `VOs/` |
| `Consumer.DiceBear.Transversais` | Helpers compartilhados (claims, listas), mensagens localizadas |
| `Consumer.DiceBear.Teste` | Testes xUnit + Moq, espelhando `Controllers/` e `Servicos/` |

**Regra de dependência:** `Integracoes` nunca depende de `Servico`; `Entidades` não depende de nenhuma outra camada da solução.

## Tecnologias

- [.NET 10](https://dotnet.microsoft.com/) / ASP.NET Core Web API
- [Flurl.Http](https://flurl.dev/) para consumo da API do DiceBear
- [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore) (Swagger/OpenAPI)
- [Serilog](https://serilog.net/) para logs estruturados
- [Application Insights](https://learn.microsoft.com/azure/azure-monitor/app/app-insights-overview) (opcional)
- [xUnit](https://xunit.net/) + [Moq](https://github.com/devlooped/moq) para testes
- Docker (imagem baseada em `mcr.microsoft.com/dotnet/aspnet:10.0`)

## Como executar

### Pré-requisitos

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- (Opcional) [Docker](https://www.docker.com/) para execução em container

### Localmente

```powershell
# Clonar o repositório
git clone https://github.com/danhpaiva/integration-dicebear-avatar-net.git
cd integration-dicebear-avatar-net

# Restaurar e compilar
dotnet build Consumer.DiceBear.slnx

# Executar a API
dotnet run --project Consumer.DiceBear.API
```

A API sobe em `http://localhost:5106` (HTTP) e `https://localhost:7169` (HTTPS), com o Swagger UI disponível em `/swagger` (desabilitado em produção). O ambiente padrão é `Local`.

### Com Docker

```powershell
docker build -f Consumer.DiceBear.API/Dockerfile -t consumer-dicebear-api .
docker run -p 8080:8080 consumer-dicebear-api
```

## Endpoints da API

### Avatar (`/api/Avatar`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/Avatar?estilo={estilo}&seed={seed}&formato={svg\|png\|jpg\|webp\|avif}` | Gera um avatar determinístico. `formato` é opcional (padrão `svg`) |
| `GET` | `/api/Avatar/estilos` | Lista os estilos de avatar disponíveis na API do DiceBear |

Todos os parâmetros são passados via **query string** (a API não recebe corpo/payload JSON). `estilo` e `seed` são obrigatórios; `formato` é opcional (padrão `svg`, aceita `svg`, `png`, `jpg`, `webp` ou `avif`).

#### Exemplos de sucesso

```powershell
# SVG (padrão) salvo em arquivo
curl "http://localhost:5106/api/Avatar?estilo=lorelei&seed=daniel" -o avatar.svg

# PNG, usando um e-mail como seed determinística
curl "http://localhost:5106/api/Avatar?estilo=bottts&seed=daniel@example.com&formato=png" -o avatar.png

# Listar os estilos disponíveis
curl "http://localhost:5106/api/Avatar/estilos"
```

Resposta de sucesso (`200 OK`, `Content-Type: image/svg+xml`): o corpo é o SVG binário do avatar (não é JSON).

Resposta de `GET /api/Avatar/estilos` (`200 OK`, `Content-Type: application/json`):

```json
["adventurer","adventurer-neutral","avataaars","avataaars-neutral","big-ears","big-ears-neutral", "..."]
```

#### Exemplos de erro

`estilo` ou `seed` ausentes — validação automática do ASP.NET Core (`400 Bad Request`):

```powershell
curl "http://localhost:5106/api/Avatar"
```

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "seed": ["The seed field is required."],
    "estilo": ["The estilo field is required."]
  },
  "traceId": "00-..."
}
```

`formato` inválido — validação de negócio, mensagem localizada (`400 Bad Request`, `Content-Type: text/plain`):

```powershell
curl "http://localhost:5106/api/Avatar?estilo=lorelei&seed=daniel&formato=bmp"
```
```text
Formato do avatar é inválido. Formatos aceitos: svg, png, jpg, webp, avif.
```

`estilo` inexistente — a API repassa a requisição ao DiceBear, que rejeita o estilo (`400 Bad Request`, `Content-Type: text/plain`):

```powershell
curl "http://localhost:5106/api/Avatar?estilo=estilo-que-nao-existe&seed=daniel"
```
```text
Erro ao obter avatar
```

> Envie o header `Accept-Language: en` para receber as mensagens de erro em inglês (localização pt-BR/en via `IStringLocalizer`).

## Configuração

As configurações seguem o padrão `appsettings.{Environment}.json` do ASP.NET Core (o ambiente `Local` lê de `appsettings.Development.json`). Principais seções:

| Seção | Descrição |
|---|---|
| `DiceBearSettings` | `BaseAddress` e `Version` da API do DiceBear (padrão: `https://api.dicebear.com`, `10.x`) |
| `ApiGateway` | Metadados de integração com AWS API Gateway, expostos no documento Swagger |
| `CorsSettings` | Origens e headers permitidos |
| `APIInfo` | Título/versão/contato exibidos no Swagger e limite do rate limiter |

## Testes

```powershell
# Executar toda a suíte
dotnet test Consumer.DiceBear.Teste

# Executar uma classe específica
dotnet test Consumer.DiceBear.Teste --filter "FullyQualifiedName~AvatarControllerTests"

# Com cobertura de código
dotnet test Consumer.DiceBear.Teste /p:CollectCoverage=true
```

## Estrutura do projeto

```
Consumer.DiceBear.API/            # Controllers, Program.cs, Swagger, appsettings
Consumer.DiceBear.Servico/        # Regras de negócio (Interface/ + Implementacao/)
Consumer.DiceBear.Integracoes/    # Integração externa com a API do DiceBear
Consumer.DiceBear.Entidades/      # VOs
Consumer.DiceBear.Transversais/   # Helpers e mensagens localizadas
Consumer.DiceBear.Teste/          # Testes xUnit + Moq
```

## Contribuindo

Contribuições são bem-vindas! Consulte o [CONTRIBUTING.md](CONTRIBUTING.md) para convenções de nomenclatura e boas práticas antes de abrir um Pull Request.

## Licença

Distribuído sob a licença MIT. Veja [LICENSE](LICENSE) para mais detalhes.
