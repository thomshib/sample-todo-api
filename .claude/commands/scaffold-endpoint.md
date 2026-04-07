Scaffold a new CRUD endpoint following the vertical slice pattern.

The feature name is: $ARGUMENTS

Create the following files under `src/TodoApi/Features/{FeatureName}/`:
- `GetAll/GetAll{Name}Endpoint.cs` + response record
- `GetById/GetById{Name}Endpoint.cs` + response record
- `Create/Create{Name}Endpoint.cs` + request/response records
- `Update/Update{Name}Endpoint.cs` + request record
- `Delete/Delete{Name}Endpoint.cs`

Follow the existing patterns in the Todos feature. Register the endpoints
in Program.cs under a new MapGroup.
