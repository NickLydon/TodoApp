namespace TodoEntities;

public class TodoList
{
    public required Guid Id { get; set; }
    public required string Title { get; set; }
    public int Version { get; set; }
    public bool IsComplete { get; set; }
    public required string OwnerId { get; init; }

    public ICollection<Todo> Items { get; set; } = new List<Todo>();
}
