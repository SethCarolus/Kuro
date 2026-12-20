namespace KuroCore;

public class Task
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required bool IsCompleted { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public Priority? Priority { get; set; }
    public Category? Category { get; set; }
    public required List<Tag> Tags { get; set; }
    public Task(int id, string name, DateTime createdAt, bool isCompleted = false, string? description = "", Category? category = null, DateTime? dueDate = null, Priority? priority = null, List<Tag>? tags = null)
    {
        Id = id;
        Name = name;
        Description = description;
        IsCompleted = isCompleted;
        CreatedAt = createdAt;
        DueDate = dueDate;
        Priority = priority;
        Category = category;
        Tags = tags ?? [];
    }
}