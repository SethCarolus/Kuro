using System.Diagnostics.CodeAnalysis;

namespace KuroCore;

public class Tag
{
    public required int Id { get; set; }
    public required string Name { get; set; }

    [SetsRequiredMembers]
    public Tag(int id, string name)
    {
        Id = id;
        Name = name;
    }
}