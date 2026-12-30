using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kuro.Models;
using Kuro.Services;

namespace Kuro.ViewModels;

public partial class EditTaskViewModel : ViewModelBase
{
    private readonly IWorkspaceService _workspace;
    private readonly System.Action _close;

    public ReadOnlyObservableCollection<CategoryModel> Categories => _workspace.Categories;
    public ReadOnlyObservableCollection<PriorityModel> Priorities => _workspace.Priorities;

    [ObservableProperty]
    private TaskModel? _selectedTask;
    [ObservableProperty]
    private TaskModel? _editTask;
    [ObservableProperty]
    private bool _isOpen;

    public EditTaskViewModel(IWorkspaceService workspace, System.Action close)
    {
        _workspace = workspace;
        _close = close;
    }

    public void Open(TaskModel task)
    {
        SelectedTask = task;
        IsOpen = true;
        EditTask = new TaskModel(task)
        {
            Category = task.Category is null
                ? null
                : _workspace.Categories.FirstOrDefault(category => category.Id == task.Category.Id),
            Priority = task.Priority is null
                ? null
                : _workspace.Priorities.FirstOrDefault(priority => priority.Id == task.Priority.Id)
        };
    }

    public void Close()
    {
        SelectedTask = null;
        EditTask = null;
        IsOpen = false;
    }

    [RelayCommand]
    private void CloseEditor() => _close();

    [RelayCommand]
    private void SaveTask()
    {
        if (EditTask is null || string.IsNullOrWhiteSpace(EditTask.Name))
            return;

        EditTask.Name = EditTask.Name.Trim();
        if (_workspace.SaveTask(EditTask))
            _close();
    }

    [RelayCommand]
    private void DeleteTask()
    {
        if (SelectedTask is not null && _workspace.DeleteTask(SelectedTask.Id))
            _close();
    }

    [RelayCommand]
    private void ClearTaskPriority()
    {
        if (EditTask is not null)
            EditTask.Priority = null;
    }
}
