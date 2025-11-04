using TodoApi.TodoLists;

namespace TodoApi.Tests;

public class TodoListApiTests(RabbitMqFixture rabbitMqFixture) : IClassFixture<RabbitMqFixture>
{
    [Fact]
    public async Task PostTodoListsShouldBeIdempotent()
    {
        var userId = "34";
        await using var application = new TodoApplication(rabbitMqFixture.ConnectionString());
        await using var db = application.CreateTodoDbContext();
        await application.CreateUserAsync(userId);

        var client = application.CreateClient(userId);
        var response = await client.PostAsJsonAsync(
            "/todo-lists",
            new TodoItem { Title = "Study topics" }
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<TodoListResponse>();
        Assert.NotNull(content);
        Assert.NotEqual(Guid.Empty, content.Id);
        Assert.Equal("Study topics", content.Title);
        Assert.Empty(content.Items);
        Assert.Equal(0, content.Version);
        Assert.False(content.IsComplete);
        var firstId = content.Id;

        response = await client.PostAsJsonAsync(
            "/todo-lists",
            new TodoItem { Title = "Study topics" }
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        content = await response.Content.ReadFromJsonAsync<TodoListResponse>();
        Assert.NotNull(content);
        Assert.Equal(firstId, content.Id);
    }
}
