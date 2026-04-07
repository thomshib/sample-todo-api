using FluentValidation;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Interfaces;

namespace TodoApi.Features.Todos.Update;

public static class UpdateTodoEndpoint
{
    public static async Task<IResult> HandleAsync(
        int id,
        UpdateTodoRequest request,
        IValidator<UpdateTodoRequest> validator,
        ITodoRepository repository,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return TypedResults.ValidationProblem(validationResult.ToDictionary());

        var item = new TodoItem
        {
            Title = request.Title,
            Description = request.Description,
            IsComplete = request.IsComplete
        };

        var updated = await repository.UpdateAsync(id, item, cancellationToken);
        if (updated is null)
            return TypedResults.NotFound();

        return TypedResults.NoContent();
    }
}

public record UpdateTodoRequest(string Title, string? Description, bool IsComplete);

public class UpdateTodoRequestValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}
