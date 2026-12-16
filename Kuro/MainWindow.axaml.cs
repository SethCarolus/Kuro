using Avalonia.Controls;
using KuroCore;
using System;
using System.Collections.ObjectModel;

namespace Kuro;

public partial class MainWindow : Window
{
    private ObservableCollection<Task> _tasks = new();
    private int _nextId = 1;

    public MainWindow()
    {
        InitializeComponent();
        TaskList.ItemsSource = _tasks;
    }

    private void AddButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var title = TaskInput.Text?.Trim();
        if (string.IsNullOrEmpty(title))
            return;

        var task = new Task
        {
            Id = _nextId++,
            Title = title,
            CreatedAt = DateTime.Now
        };

        _tasks.Add(task);
        TaskInput.Text = "";
    }
}