using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TodoApi.Features.Todos.Create;
using TodoApi.Features.Todos.GetAll;

namespace TodoApi.IntegrationTests.Endpoints;

public class TodoEndpointsTests(TodoApiFactory factory) : IClassFixture<TodoApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Should_ReturnEmptyList_When_NoTodosExist()
    {
        // Act
        var response = await _client.GetAsync("/api/todos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var todos = await response.Content.ReadFromJsonAsync<List<GetAllTodosResponse>>();
        todos.Should().NotBeNull();
        todos.Should().BeEmpty();
    }

    [Fact]
    public async Task Should_CreateTodo_When_ValidRequest()
    {
        // Arrange
        var request = new CreateTodoRequest("Test Todo", "A test description");

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<CreateTodoResponse>();
        created.Should().NotBeNull();
        created!.Title.Should().Be("Test Todo");
        created.Description.Should().Be("A test description");
        created.IsComplete.Should().BeFalse();
    }

    [Fact]
    public async Task Should_ReturnValidationError_When_TitleIsEmpty()
    {
        // Arrange
        var request = new CreateTodoRequest("", null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/todos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Should_ReturnNotFound_When_TodoDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/api/todos/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Should_DeleteTodo_When_TodoExists()
    {
        // Arrange
        var request = new CreateTodoRequest("To Delete", null);
        var createResponse = await _client.PostAsJsonAsync("/api/todos", request);
        var created = await createResponse.Content.ReadFromJsonAsync<CreateTodoResponse>();

        // Act
        var response = await _client.DeleteAsync($"/api/todos/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
