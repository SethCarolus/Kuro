using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Kuro.Models;

public partial class TaskModel : ObservableObject
{
    [ObservableProperty]
    private int _id;
    [ObservableProperty]
    private string _name = "";
    [ObservableProperty]
    private string? _description;
    [ObservableProperty]
    private bool _isCompleted;
    [ObservableProperty]
    private DateTime _createdAt;
    [ObservableProperty]
    private DateTime? _dueDate;
    [ObservableProperty]
    private PriorityModel? _priority;
    [ObservableProperty]
    private CategoryModel? _category;
    [ObservableProperty]
    private List<TagModel> _tags = [];

    public TaskModel(
        int id,
        string name,
        DateTime createdAt,
        bool isCompleted = false,
        string? description = "",
        CategoryModel? category = null,
        DateTime? dueDate = null,
        PriorityModel? priority = null,
        List<TagModel>? tags = null)
    {
        Id = id;
        Name = name;
        Description = description;
        IsCompleted = isCompleted;
        CreatedAt = createdAt;
        DueDate = dueDate;
        Priority = priority;
        Category = category;
        Tags = tags?.Select(tag => new TagModel(tag)).ToList() ?? [];
    }

    public TaskModel(TaskModel other)
    {
        ArgumentNullException.ThrowIfNull(other);

        Id = other.Id;
        Name = other.Name;
        Description = other.Description;
        IsCompleted = other.IsCompleted;
        CreatedAt = other.CreatedAt;
        DueDate = other.DueDate;
        Category = other.Category is null ? null : new CategoryModel(other.Category);
        Priority = other.Priority is null ? null : new PriorityModel(other.Priority);
        Tags = other.Tags.Select(tag => new TagModel(tag)).ToList();
    }
}
