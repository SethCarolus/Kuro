namespace KuroCore;

public class Priority 
{
    public int Id { get; set; } 
    public string Name { get; set; }

    public Priority(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public Priority(Priority other)
    {
        Id = other.Id;
        Name = other.Name;
    }
}