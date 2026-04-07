Generate `.http` files for testing API endpoints.

Scan all endpoint registrations in `Program.cs` and `Features/` folders.
For each endpoint, generate a request in `tests/http/todos.http` using the
REST Client format:

```
### Get All Todos
GET {{host}}/api/todos
Accept: application/json

### Create Todo
POST {{host}}/api/todos
Content-Type: application/json

{
  "title": "Sample todo",
  "isComplete": false
}
```

Include a `tests/http/http-client.env.json` with:
```json
{
  "dev": { "host": "https://localhost:5001" }
}
```
