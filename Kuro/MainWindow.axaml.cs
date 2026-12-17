using Avalonia.Controls;
using KuroCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Kuro;

public partial class MainWindow : Window
{
    private ObservableCollection<Task> _tasks = new();
    private int _nextId = 1;
    private Task? _selectedTask;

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

    private void TaskList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedTask = TaskList.SelectedItem as Task;
        if (_selectedTask == null)
        {
            EditPanel.IsVisible = false;
            return;
        }

        EditPanel.IsVisible = true;
        EditCompleted.IsChecked = _selectedTask.IsCompleted;
        EditTitle.Text = _selectedTask.Title;
        EditDescription.Text = _selectedTask.Description;
        EditCategory.Text = _selectedTask.Category;
        EditTags.Text = string.Join(", ", _selectedTask.Tags);
    }

    private void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedTask == null)
            return;

        _selectedTask.IsCompleted = EditCompleted.IsChecked == true;
        _selectedTask.Title = EditTitle.Text?.Trim() ?? "";
        _selectedTask.Description = EditDescription.Text?.Trim() ?? "";
        _selectedTask.Category = EditCategory.Text?.Trim() ?? "";
        _selectedTask.Tags = ParseTags(EditTags.Text);

        // Refresh list
        TaskList.ItemsSource = null;
        TaskList.ItemsSource = _tasks;
    }

    private void DeleteButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedTask == null)
            return;

        _tasks.Remove(_selectedTask);
        _selectedTask = null;
        EditPanel.IsVisible = false;
    }

    private List<string> ParseTags(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new List<string>();
        return input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}