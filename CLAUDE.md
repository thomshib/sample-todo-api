# Todo API - Project Guide

## Overview
ASP.NET 10 minimal API for managing todo items. Uses vertical slice architecture
with EF Core and SQLite for persistence.

## Tech Stack
- .NET 10 / ASP.NET Core 10 minimal APIs
- Entity Framework Core 10 (SQLite for dev, PostgreSQL for prod)
- xUnit + WebApplicationFactory for testing
- FluentValidation for request validation
- FluentAssertions for test assertions
- NSubstitute for mocking

## Build & Run
- `dotnet build` — build the solution
- `dotnet run --project src/TodoApi` — run the API (https://localhost:5001)
- `dotnet test` — run all tests
- `dotnet ef migrations add <Name> --project src/TodoApi` — add a migration
- `dotnet ef database update --project src/TodoApi` — apply migrations

## Architecture
- **Vertical slices**: each feature lives in `Features/{Feature}/{Operation}/`
- **Minimal APIs**: endpoints are static methods mapped in `Program.cs`
- **No controllers** — use `MapGet`, `MapPost`, etc. with typed handlers
- **Repository pattern** over EF Core DbContext

## Conventions
- Use `record` types for request/response DTOs
- Use `TypedResults` for endpoint return types (not `IResult`)
- Async all the way — every I/O method is async
- Endpoints grouped with `MapGroup("/api/todos")`
- Use ProblemDetails for error responses
- Tests follow Arrange-Act-Assert pattern
- Test class names: `{Feature}Tests`, method names: `Should_{Expected}_When_{Condition}`
- File-scoped namespaces everywhere

## Do NOT
- Do not use controllers or MVC patterns
- Do not add Swagger/OpenAPI unless asked — .NET 10 has built-in OpenAPI
- Do not use MediatR — keep it simple with direct service calls
- Do not add authentication unless explicitly requested
- Do not use `async void` except in event handlers
