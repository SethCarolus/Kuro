using CommunityToolkit.Mvvm.ComponentModel;

namespace Kuro.Models;

public partial class PriorityModel : ObservableObject
{
    [ObservableProperty]
    private int _id;
    [ObservableProperty]
    private string _name = "";

    public PriorityModel(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public PriorityModel(PriorityModel other)
        : this(other.Id, other.Name)
    {
    }
}
