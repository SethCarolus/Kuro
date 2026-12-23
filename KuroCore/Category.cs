namespace KuroCore;

public class Category
{
    public int Id { get; set; } 
    public string Name { get; set; }
    public Priority? Priority { get; set; }

    public Category(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public Category(Category other)
    {
        Id = other.Id;
        Name = other.Name;
        Priority = other.Priority;
    }
}