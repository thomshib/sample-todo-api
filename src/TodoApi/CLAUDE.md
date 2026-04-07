# TodoApi Project

This is the main Web API project. It uses:
- Minimal APIs with endpoint classes in `Features/`
- EF Core with SQLite (`AppDbContext` in `Infrastructure/Data/`)
- FluentValidation validators co-located with endpoint request DTOs
- Repository pattern (`ITodoRepository` → `TodoRepository`)

## Adding a new endpoint
1. Create a folder under `Features/{FeatureName}/{Operation}/`
2. Add an endpoint class with a static `HandleAsync` method
3. Add request/response records in the same file
4. Add a FluentValidation validator for request DTOs
5. Register the endpoint in `Program.cs` using `MapGroup`
