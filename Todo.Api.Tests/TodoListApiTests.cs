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

        var content = await GetTodoList(client, todoList.Id);
        Assert.NotNull(content);
        Assert.Equal(todoList.Id, content.Id);
        Assert.Equal("Study topics", content.Title);
        Assert.Empty(content.Items);
        Assert.Equal(0, content.Version);
        Assert.False(content.IsComplete);
    }

    [Fact]
    public async Task MarkToDoListCompleteWhenAllItemsAreComplete()
    {
        var userId = "34";
        await using var application = new TodoApplication(rabbitMqFixture.ConnectionString());
        await using var db = application.CreateTodoDbContext();
        await application.CreateUserAsync(userId);

        var client = application.CreateClient(userId);

        var todoList = await CreateTodoList(client);

        var todo1 = await CreateTodo(client, todoList.Id, "Read about integration tests");
        todoList = await GetTodoList(client, todoList.Id);
        Assert.False(todoList.IsComplete);
        Assert.Equal(1, todoList.Version);

        var todo2 = await CreateTodo(client, todoList.Id, "Read about aspire");
        todoList = await GetTodoList(client, todoList.Id);
        Assert.False(todoList.IsComplete);
        Assert.Equal(2, todoList.Version);

        todo1.IsComplete = true;
        await UpdateItem(client, todo1);
        todoList = await GetTodoList(client, todoList.Id);
        Assert.False(todoList.IsComplete);
        Assert.Equal(3, todoList.Version);

        todo2.IsComplete = true;
        await UpdateItem(client, todo2);
        todoList = await GetTodoList(client, todoList.Id);
        Assert.True(todoList.IsComplete);
        Assert.Equal(4, todoList.Version);
    }

    private static async Task<TodoItem> CreateTodo(HttpClient client, Guid todoListId, string title)
    {
        var response = await client.PostAsJsonAsync(
            "/todos",
            new TodoItem { Title = title, TodoListId = todoListId }
        );
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(content);
        return content;
    }

    private static async Task<HttpResponseMessage> UpdateItem(HttpClient client, TodoItem todoItem)
    {
        var content = await client.PutAsJsonAsync($"/todos/{todoItem.Id}", todoItem);
        content.EnsureSuccessStatusCode();
        return content;
    }

    private static async Task<TodoListResponse> GetTodoList(HttpClient client, Guid todoListId)
    {
        var todoListResponse = await client.GetFromJsonAsync<TodoListResponse>(
            $"/todo-lists/{todoListId}"
        );
        Assert.NotNull(todoListResponse);
        return todoListResponse;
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
