namespace TodoEntities;

public class TodoList
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public int Version { get; set; }
    public bool IsComplete { get; set; }
    public required string OwnerId { get; init; }

    public ICollection<Todo> Items { get; set; } = new List<Todo>();

    public void AddItem(Todo todo)
    {
        Items.Add(todo);
        IsComplete = false;
        Version++;
    }

    public void MarkComplete(int todoId, bool isComplete)
    {
        var item = Items.Single(i => i.Id == todoId);
        item.IsComplete = isComplete;

        IsComplete = Items.All(i => i.IsComplete);
        Version++;
    }
}
