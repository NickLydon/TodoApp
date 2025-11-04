using TodoApi.TodoLists;
using TodoEntities;

namespace TodoApi;

public static class TodoMappingExtensions
{
    public static TodoItem AsTodoItem(this Todo todo)
    {
        return new()
        {
            Id = todo.Id,
            Title = todo.Title,
            IsComplete = todo.IsComplete,
        };
    }

    public static TodoListResponse ToResponse(this TodoList todoList) =>
        new(
            todoList.Id,
            todoList.Title,
            todoList.Version,
            todoList.Items.Select(i => i.AsTodoItem()),
            todoList.IsComplete
        );
}
