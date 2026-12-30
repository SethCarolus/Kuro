using CommunityToolkit.Mvvm.ComponentModel;

namespace Kuro.Models;

public partial class CategoryModel : ObservableObject
{
    [ObservableProperty]
    private int _id;
    [ObservableProperty]
    private string _name = "";
    [ObservableProperty]
    private PriorityModel? _priority;

    public CategoryModel(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public CategoryModel(CategoryModel other)
        : this(other.Id, other.Name)
    {
        Priority = other.Priority is null ? null : new PriorityModel(other.Priority);
    }
}
