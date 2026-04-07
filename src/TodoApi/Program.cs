using TodoApi.Features.Todos.Create;
using TodoApi.Features.Todos.Delete;
using TodoApi.Features.Todos.GetAll;
using TodoApi.Features.Todos.GetById;
using TodoApi.Features.Todos.Update;
using TodoApi.Infrastructure.Data;
using TodoApi.Shared.Extensions;
using TodoApi.Shared.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

var todos = app.MapGroup("/api/todos")
    .WithTags("Todos");

todos.MapGet("/", GetAllTodosEndpoint.HandleAsync);
todos.MapGet("/{id:int}", GetTodoByIdEndpoint.HandleAsync);
todos.MapPost("/", CreateTodoEndpoint.HandleAsync);
todos.MapPut("/{id:int}", UpdateTodoEndpoint.HandleAsync);
todos.MapDelete("/{id:int}", DeleteTodoEndpoint.HandleAsync);

app.Run();

public partial class Program;
