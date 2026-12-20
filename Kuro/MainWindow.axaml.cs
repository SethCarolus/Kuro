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
    private ObservableCollection<Category> _categories = new();
    private int _nextId = 1;
    private Task? _selectedTask;
    private Category? _selectedCategory;

    public MainWindow()
    {
        InitializeComponent();

        // fallback category so tasks always have a parent, like we spoke about before. remove it if you dont like it, but i think it works well
        _categories.Add(new Category { Name = "General" });

        EditPriority.ItemsSource = Enum.GetValues<Priority>();
        EditCategoryPriority.ItemsSource = Enum.GetValues<Priority>();

        // set once, never reset again
        CategoryView.ItemsSource = _categories;

        RefreshList();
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
            CreatedAt = DateTime.Now,
            Category = GetCategory(CategoryInput.Text?.Trim())
        };

        _tasks.Add(task);
        TaskInput.Text = "";
        CategoryInput.Text = "";
        RefreshList();
    }

    // returns the category with the given name, creating it when needed
    private Category GetCategory(string? name)
    {
        if (string.IsNullOrEmpty(name))
            return _categories[0];

        var category = _categories.FirstOrDefault(c => c.Name == name);
        if (category == null)
        {
            category = new Category { Name = name };
            _categories.Add(category);
        }

        return category;
    }

    private void CategoryRow_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not Category category)
            return;

        _selectedCategory = category;
        _selectedTask = null;

        EditPanel.IsVisible = true;
        TaskEdit.IsVisible = false;
        CategoryEdit.IsVisible = true;

        EditCategoryName.Text = category.Name;
        EditCategoryPriority.SelectedItem = category.Priority;
    }

    private void TaskRow_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not Task task)
            return;

        _selectedTask = task;
        _selectedCategory = null;

        EditPanel.IsVisible = true;
        TaskEdit.IsVisible = true;
        CategoryEdit.IsVisible = false;

        EditCompleted.IsChecked = task.IsCompleted;
        EditTitle.Text = task.Title;
        EditDescription.Text = task.Description;
        EditCategory.Text = task.Category.Name;
        EditTags.Text = string.Join(", ", task.Tags);
        EditPriority.SelectedItem = task.Priority;
    }

    private void SaveTaskButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedTask == null)
            return;

        _selectedTask.IsCompleted = EditCompleted.IsChecked == true;
        _selectedTask.Title = EditTitle.Text?.Trim() ?? "";
        _selectedTask.Description = EditDescription.Text?.Trim() ?? "";
        _selectedTask.Tags = ParseTags(EditTags.Text);
        _selectedTask.Priority = EditPriority.SelectedItem as Priority?;

        RefreshList();
    }

    private void SaveCategoryButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedCategory == null)
            return;

        var name = EditCategoryName.Text?.Trim();
        if (string.IsNullOrEmpty(name))
            return;

        // dont allow two categories with the same name
        if (_categories.Any(c => c.Name == name && c != _selectedCategory))
            return;

        _selectedCategory.Name = name;
        _selectedCategory.Priority = EditCategoryPriority.SelectedItem as Priority?;

        RefreshList();
    }

    private void ClearPriorityButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedTask == null)
            return;

        _selectedTask.Priority = null;
        EditPriority.SelectedItem = null;
        RefreshList();
    }

    private void ClearCategoryPriorityButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedCategory == null)
            return;

        _selectedCategory.Priority = null;
        EditCategoryPriority.SelectedItem = null;
        RefreshList();
    }

    private void DeleteTaskButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedTask == null)
            return;

        _tasks.Remove(_selectedTask);
        _selectedTask = null;
        EditPanel.IsVisible = false;
        RefreshList();
    }

    private void DeleteCategoryButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // general is the fallback category so it cant be deleted
        if (_selectedCategory == null || _selectedCategory.Name == "General")
            return;

        foreach (var task in _tasks.Where(t => t.Category == _selectedCategory).ToList())
            _tasks.Remove(task);

        _categories.Remove(_selectedCategory);
        _selectedCategory = null;
        EditPanel.IsVisible = false;
        RefreshList();
    }

    // sync the tasks inside each category, never reset ItemsSource
    private void RefreshList()
    {
        foreach (var category in _categories)
        {
            category.Tasks.Clear();

            foreach (var task in _tasks.Where(t => t.Category == category))
                category.Tasks.Add(task);
        }
    }

    private List<string> ParseTags(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new List<string>();
        return input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}