using FluentValidation;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Interfaces;

namespace TodoApi.Features.Todos.Create;

public static class CreateTodoEndpoint
{
    public static async Task<IResult> HandleAsync(
        CreateTodoRequest request,
        IValidator<CreateTodoRequest> validator,
        ITodoRepository repository,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return TypedResults.ValidationProblem(validationResult.ToDictionary());

        var item = new TodoItem
        {
            Title = request.Title,
            Description = request.Description
        };

        var created = await repository.CreateAsync(item, cancellationToken);

        var response = new CreateTodoResponse(
            created.Id, created.Title, created.Description, created.IsComplete, created.CreatedAt);

        return TypedResults.Created($"/api/todos/{created.Id}", response);
    }
}

public record CreateTodoRequest(string Title, string? Description);

public record CreateTodoResponse(
    int Id,
    string Title,
    string? Description,
    bool IsComplete,
    DateTime CreatedAt);

public class CreateTodoRequestValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}
