using System.ComponentModel.DataAnnotations;

namespace TodoEntities;

public class Todo
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = default!;
    public bool IsComplete { get; set; }

    [Required]
    public string OwnerId { get; set; } = default!;

    public Guid SyntheticId { get; set; }

    public Guid? TodoListId { get; set; }

    public TodoList? TodoList { get; set; }
}
