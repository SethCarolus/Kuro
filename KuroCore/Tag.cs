public class Tag
{
    public required int Id { get; set; }
    public required string Name { get; set; }

    public Tag(int id, string name)
    {
        Id = id;
        Name = name;
    }
}