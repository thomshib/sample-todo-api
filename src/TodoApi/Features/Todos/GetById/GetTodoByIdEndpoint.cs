using TodoApi.Domain.Interfaces;

namespace TodoApi.Features.Todos.GetById;

public static class GetTodoByIdEndpoint
{
    public static async Task<IResult> HandleAsync(
        int id,
        ITodoRepository repository,
        CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
            return TypedResults.NotFound();

        var response = new GetTodoByIdResponse(
            todo.Id, todo.Title, todo.Description, todo.IsComplete, todo.CreatedAt, todo.CompletedAt);

        return TypedResults.Ok(response);
    }
}

public record GetTodoByIdResponse(
    int Id,
    string Title,
    string? Description,
    bool IsComplete,
    DateTime CreatedAt,
    DateTime? CompletedAt);
