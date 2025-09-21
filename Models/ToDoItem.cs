public class ToDoItem
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public bool IsCompleted { get; set; }

    public Guid? ParentId { get; set; }
    public ToDoItem? Parent { get; set; }
    public List<ToDoItem> SubTasks { get; set; } = new();
}