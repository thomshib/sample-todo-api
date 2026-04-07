using TodoApi.Domain.Interfaces;

namespace TodoApi.Features.Todos.GetAll;

public static class GetAllTodosEndpoint
{
    public static async Task<IResult> HandleAsync(
        ITodoRepository repository,
        CancellationToken cancellationToken)
    {
        var todos = await repository.GetAllAsync(cancellationToken);
        var response = todos.Select(t => new GetAllTodosResponse(
            t.Id, t.Title, t.Description, t.IsComplete, t.CreatedAt, t.CompletedAt));

        return TypedResults.Ok(response);
    }
}

public record GetAllTodosResponse(
    int Id,
    string Title,
    string? Description,
    bool IsComplete,
    DateTime CreatedAt,
    DateTime? CompletedAt);
