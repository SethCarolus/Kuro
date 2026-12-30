using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kuro.Models;
using Kuro.Services;

namespace Kuro.ViewModels;

public partial class TaskListViewModel : ViewModelBase
{
    private readonly IWorkspaceService _workspace;
    private readonly System.Action<TaskModel> _openTask;

    public ReadOnlyObservableCollection<TaskModel> Tasks => _workspace.Tasks;
    public ReadOnlyObservableCollection<CategoryModel> Categories => _workspace.Categories;
    public ReadOnlyObservableCollection<PriorityModel> Priorities => _workspace.Priorities;

    public List<TaskModel> VisibleTasks => FilterCategory is null
        ? Tasks.ToList()
        : Tasks.Where(task => task.Category?.Id == FilterCategory.Id).ToList();

    [ObservableProperty]
    private string? _taskName;
    [ObservableProperty]
    private CategoryModel? _taskCategory;
    [ObservableProperty]
    private CategoryModel? _filterCategory;

    public TaskListViewModel(IWorkspaceService workspace, System.Action<TaskModel> openTask)
    {
        _workspace = workspace;
        _openTask = openTask;
        ((INotifyCollectionChanged)Tasks).CollectionChanged += OnTasksChanged;
        foreach (var task in Tasks)
            task.PropertyChanged += OnTaskChanged;
    }

    [RelayCommand]
    private void AddTask()
    {
        var name = TaskName?.Trim();
        if (string.IsNullOrWhiteSpace(name) || TaskCategory is null)
            return;

        _workspace.AddTask(name, TaskCategory);
        TaskName = "";
        RefreshTasks();
    }

    [RelayCommand]
    private void ShowTask(TaskModel task) => _openTask(task);

    public void OnCategoryDeleted(CategoryModel category)
    {
        if (TaskCategory?.Id == category.Id)
            TaskCategory = Categories[0];
        if (FilterCategory?.Id == category.Id)
            FilterCategory = null;
    }

    private void OnTasksChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (args.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var task in Tasks)
                task.PropertyChanged += OnTaskChanged;
        }
        else
        {
            if (args.OldItems is not null)
            {
                foreach (TaskModel task in args.OldItems)
                    task.PropertyChanged -= OnTaskChanged;
            }

            if (args.NewItems is not null)
            {
                foreach (TaskModel task in args.NewItems)
                    task.PropertyChanged += OnTaskChanged;
            }
        }
        RefreshTasks();
    }

    private void OnTaskChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(TaskModel.Category))
            RefreshTasks();
    }

    private void RefreshTasks() => OnPropertyChanged(nameof(VisibleTasks));

    partial void OnFilterCategoryChanged(CategoryModel? value) => RefreshTasks();
}
