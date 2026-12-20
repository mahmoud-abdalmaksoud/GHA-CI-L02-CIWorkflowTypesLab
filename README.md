# GHA-CI-L02-CIWorkflowTypesLab

A deliberately small Ticket Ordering API used to learn professional GitHub Actions CI architecture.

## Learning purpose

This repository is the clean baseline for Lesson 02. It contains a working application and unit tests, but **does not contain active GitHub Actions workflows**. You will design and implement the four CI responsibilities during the workshop.

## Technology

- .NET 10 LTS
- ASP.NET Core Web API
- C#
- xUnit.net v3
- NuGet
- Git and GitHub

Package versions were checked against NuGet on 2026-12-20:
- `Microsoft.NET.Test.Sdk` 18.13.0
- `xunit.v3` 4.0.4
- `xunit.runner.visualstudio` 4.0.2

## Prerequisites

1. Install the latest servicing release of the **.NET 10 SDK**.
2. Install Git.
3. Use PowerShell on Windows for the local lab commands.
4. Use Visual Studio 2022+, Visual Studio Code, or JetBrains Rider if desired.

Verify the SDK:

```powershell
dotnet --info
dotnet --list-sdks
```

The repository's `global.json` requests the .NET 10 SDK family and allows the latest installed feature band in that family.

## Baseline validation

Run these commands from the repository root:

```powershell
dotnet restore .\TicketOrdering.sln
dotnet build .\TicketOrdering.sln --no-restore
dotnet test .\TicketOrdering.sln --no-build --verbosity normal
```

Start the API:

```powershell
dotnet run --project .\src\TicketOrdering.Api\TicketOrdering.Api.csproj
```

The included launch profile listens at `http://localhost:5080`.

### Try the API

Create an order:

```powershell
$body = @{
    customerName = "Alex"
    ticketType = "Standard"
    quantity = 2
    unitPrice = 50
} | ConvertTo-Json

$order = Invoke-RestMethod `
    -Method Post `
    -Uri "http://localhost:5080/api/orders" `
    -ContentType "application/json" `
    -Body $body

$order
```

Retrieve all orders:

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5080/api/orders"
```

Retrieve one order (use the `id` returned by the POST request):

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5080/api/orders/$($order.id)"
```

The API uses an in-memory store. Data is intentionally lost when the process stops. This is a CI learning lab, not a production ticketing system.

## Repository structure

```text
src/TicketOrdering.Api/       ASP.NET Core API, models, controller, service
tests/TicketOrdering.Tests/   xUnit unit tests for business rules
.github/workflows/            Intentionally contains no active workflows
.github/workflows/templates/  Inactive workflow design templates
experiments/                  Reserved for isolated controlled scenarios
docs/                         Architecture, responsibility matrix, experiment log
.editorconfig                 Shared editor conventions
global.json                   .NET SDK selection policy
Directory.Build.props         Shared MSBuild/compiler settings
TicketOrdering.sln            Solution entry point
```

## What is intentionally not implemented yet

- Integration CI workflow
- Quality Control CI workflow
- Security Testing CI workflow
- Packaging CI workflow
- Workflow triggers and filters
- Workflow permissions
- Mandatory/advisory quality gates
- Security failure policy
- Package validation and artifact upload

The files under `.github/workflows/templates/` end in `.template`, not `.yml` or `.yaml`. They are intentionally inactive and are not GitHub Actions workflows.

## Scope boundaries

No database, Entity Framework Core, authentication, message broker, Redis, Kubernetes, microservices, or cloud deployment is included. Add none of these unless a later experiment explicitly requires it.
