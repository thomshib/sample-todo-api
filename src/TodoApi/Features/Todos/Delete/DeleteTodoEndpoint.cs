using TodoApi.Domain.Interfaces;

namespace TodoApi.Features.Todos.Delete;

public static class DeleteTodoEndpoint
{
    public static async Task<IResult> HandleAsync(
        int id,
        ITodoRepository repository,
        CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return TypedResults.NotFound();

        return TypedResults.NoContent();
    }
}
