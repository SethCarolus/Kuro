using System;
using System.Collections.ObjectModel;
using System.Linq;
using Kuro.Models;

namespace Kuro.Services;

public sealed class WorkspaceService : IWorkspaceService
{
    private readonly ObservableCollection<CategoryModel> _categories =
    [
        new CategoryModel(0, "General"),
        new CategoryModel(1, "School"),
        new CategoryModel(2, "Work")
    ];
    private readonly ObservableCollection<PriorityModel> _priorities =
    [
        new PriorityModel(0, "Low"),
        new PriorityModel(1, "Medium"),
        new PriorityModel(2, "High")
    ];
    private readonly ObservableCollection<TaskModel> _tasks = [];

    public ReadOnlyObservableCollection<CategoryModel> Categories { get; }
    public ReadOnlyObservableCollection<PriorityModel> Priorities { get; }
    public ReadOnlyObservableCollection<TaskModel> Tasks { get; }

    public WorkspaceService()
    {
        Categories = new ReadOnlyObservableCollection<CategoryModel>(_categories);
        Priorities = new ReadOnlyObservableCollection<PriorityModel>(_priorities);
        Tasks = new ReadOnlyObservableCollection<TaskModel>(_tasks);
    }

    public TaskModel AddTask(string name, CategoryModel category)
    {
        ArgumentNullException.ThrowIfNull(category);
        var canonicalCategory = FindCategory(category.Id)
            ?? throw new ArgumentException("The category does not belong to this workspace.", nameof(category));
        var task = new TaskModel(NextId(_tasks.Select(item => item.Id)), name, DateTime.Now)
        {
            Category = canonicalCategory
        };
        _tasks.Add(task);
        return task;
    }

    public CategoryModel AddCategory(string name)
    {
        var category = new CategoryModel(NextId(_categories.Select(item => item.Id)), name);
        _categories.Add(category);
        return category;
    }

    public bool SaveTask(TaskModel task)
    {
        ArgumentNullException.ThrowIfNull(task);
        var existing = _tasks.FirstOrDefault(item => item.Id == task.Id);
        if (existing is null)
            return false;

        existing.Name = task.Name;
        existing.Description = task.Description;
        existing.IsCompleted = task.IsCompleted;
        existing.DueDate = task.DueDate;
        existing.Category = task.Category is null ? null : FindCategory(task.Category.Id);
        existing.Priority = task.Priority is null ? null : FindPriority(task.Priority.Id);
        existing.Tags = task.Tags.Select(tag => new TagModel(tag)).ToList();
        return true;
    }

    public bool DeleteTask(int taskId)
    {
        var task = _tasks.FirstOrDefault(item => item.Id == taskId);
        return task is not null && _tasks.Remove(task);
    }

    public bool SaveCategory(CategoryModel category)
    {
        ArgumentNullException.ThrowIfNull(category);
        var existing = FindCategory(category.Id);
        if (existing is null)
            return false;

        existing.Name = category.Name;
        existing.Priority = category.Priority is null ? null : FindPriority(category.Priority.Id);
        return true;
    }

    public bool DeleteCategory(int categoryId)
    {
        if (_categories.Count <= 1 || _categories[0].Id == categoryId)
            return false;

        var category = FindCategory(categoryId);
        if (category is null)
            return false;

        var fallback = _categories[0];
        foreach (var task in _tasks.Where(item => item.Category?.Id == categoryId))
            task.Category = fallback;

        return _categories.Remove(category);
    }

    private CategoryModel? FindCategory(int id) =>
        _categories.FirstOrDefault(category => category.Id == id);

    private PriorityModel? FindPriority(int id) =>
        _priorities.FirstOrDefault(priority => priority.Id == id);

    private static int NextId(System.Collections.Generic.IEnumerable<int> ids) =>
        ids.DefaultIfEmpty(-1).Max() + 1;
}
