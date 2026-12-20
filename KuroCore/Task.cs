using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KuroCore;

// notify so the pill and the title update without rebuilding the list
public class Task : INotifyPropertyChanged
{
    private string _title = "";
    private string _description = "";
    private bool _isCompleted;
    private Priority? _priority;

    public int Id { get; set; }

    public required string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set { _isCompleted = value; OnPropertyChanged(); }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? DueDate { get; set; }
    public required Category Category { get; set; }

    public Priority? Priority
    {
        get => _priority;
        set { _priority = value; OnPropertyChanged(); }
    }

    public List<string> Tags { get; set; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
