using CommunityToolkit.Mvvm.ComponentModel;

namespace Kuro.Models;

public partial class TagModel : ObservableObject
{
    [ObservableProperty]
    private int _id;
    [ObservableProperty]
    private string _name = "";

    public TagModel(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public TagModel(TagModel other)
        : this(other.Id, other.Name)
    {
    }
}
