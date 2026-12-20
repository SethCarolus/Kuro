using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KuroCore;

// notify so the pill and the name update without rebuilding the list
public class Category : INotifyPropertyChanged
{
    private string _name = "";
    private Priority? _priority;

    public required string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public Priority? Priority
    {
        get => _priority;
        set { _priority = value; OnPropertyChanged(); }
    }

    public ObservableCollection<Task> Tasks { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}