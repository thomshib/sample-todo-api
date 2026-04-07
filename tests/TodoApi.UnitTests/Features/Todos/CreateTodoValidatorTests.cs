using FluentAssertions;
using TodoApi.Features.Todos.Create;

namespace TodoApi.UnitTests.Features.Todos;

public class CreateTodoValidatorTests
{
    private readonly CreateTodoRequestValidator _validator = new();

    [Fact]
    public async Task Should_Pass_When_TitleIsValid()
    {
        // Arrange
        var request = new CreateTodoRequest("Valid Title", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_When_TitleIsEmpty()
    {
        // Arrange
        var request = new CreateTodoRequest("", null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Title");
    }

    [Fact]
    public async Task Should_Fail_When_TitleExceedsMaxLength()
    {
        // Arrange
        var request = new CreateTodoRequest(new string('x', 201), null);

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Title");
    }

    [Fact]
    public async Task Should_Fail_When_DescriptionExceedsMaxLength()
    {
        // Arrange
        var request = new CreateTodoRequest("Valid", new string('x', 1001));

        // Act
        var result = await _validator.ValidateAsync(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Description");
    }
}
