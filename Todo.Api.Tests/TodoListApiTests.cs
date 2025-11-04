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
        var content = await CreateTodoList(client);
        Assert.NotEqual(Guid.Empty, content.Id);
        Assert.Equal("Study topics", content.Title);
        Assert.Empty(content.Items);
        Assert.Equal(0, content.Version);
        Assert.False(content.IsComplete);
        var firstId = content.Id;

        content = await CreateTodoList(client);
        Assert.Equal(firstId, content.Id);
    }

    [Fact]
    public async Task GetList()
    {
        var userId = "34";
        await using var application = new TodoApplication(rabbitMqFixture.ConnectionString());
        await using var db = application.CreateTodoDbContext();
        await application.CreateUserAsync(userId);

        var client = application.CreateClient(userId);

        var todoList = await CreateTodoList(client);

        var content = await client.GetFromJsonAsync<TodoListResponse>($"/todo-lists/{todoList.Id}");
        Assert.NotNull(content);
        Assert.Equal(todoList.Id, content.Id);
        Assert.Equal("Study topics", content.Title);
        Assert.Empty(content.Items);
        Assert.Equal(0, content.Version);
        Assert.False(content.IsComplete);
    }

    private static async Task<TodoListResponse> CreateTodoList(
        HttpClient client,
        string title = "Study topics"
    )
    {
        var response = await client.PostAsJsonAsync("/todo-lists", new TodoItem { Title = title });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var content = await response.Content.ReadFromJsonAsync<TodoListResponse>();
        Assert.NotNull(content);
        return content;
    }
}
