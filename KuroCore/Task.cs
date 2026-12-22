using System.Diagnostics.CodeAnalysis;
using System.Linq;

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

    [SetsRequiredMembers]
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

    [SetsRequiredMembers]
    public Task(Task other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Id = other.Id;
        Name = other.Name;
        Description = other.Description;
        IsCompleted = other.IsCompleted;
        CreatedAt = other.CreatedAt;
        DueDate = other.DueDate;
        Priority = other.Priority;
        Category = other.Category is null
            ? null
            : new Category(other.Category.Id, other.Category.Name)
            {
                Priority = other.Category.Priority
            };
        Tags = [.. other.Tags.Select(tag =>
            new Tag(tag.Id, tag.Name))];
    }
}