namespace TodoApi.TodoLists;

public record CreateTodoListRequest(string Title);

public record TodoListResponse(
    Guid Id,
    string Title,
    int Version,
    IEnumerable<TodoItem> Items,
    bool IsComplete
);
