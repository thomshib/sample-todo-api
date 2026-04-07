Create and apply an EF Core migration.

Ask the user for a migration name if not provided as $ARGUMENTS.

```
dotnet ef migrations add $ARGUMENTS --project src/TodoApi
dotnet ef database update --project src/TodoApi
```
