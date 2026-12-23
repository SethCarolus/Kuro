using Avalonia.Controls;
using KuroCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Windows.Input;

namespace Kuro;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public ObservableCollection<Category> Categories { get; } = [new Category(0, "General"), new Category(1, "School"), new Category(2, "Work")];
    public ObservableCollection<Priority> Priorities { get; } = [new Priority(0, "Low"), new Priority(1, "Medium"), new Priority(2, "High")];
    public ObservableCollection<Task> Tasks { get; } = [];

    public ICommand ShowTaskCommand { get ;}
    public ICommand AddTaskCommand { get; }    
    public ICommand SaveTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand ClearTaskPriorityCommand { get; }

    public ICommand ShowCategoryCommand { get; }
    public ICommand SaveCategoryCommand { get; }
    public ICommand DeleteCategoryCommand { get; }
    public ICommand ClearCategoryPriorityCommand { get; } 

    public ICommand AddCategoryCommand { get; }

    public string? TaskName
    {
        get => _taskName;
        set
        {
            if (_taskName == value) return;
            _taskName = value;
            OnPropertyChanged();
        }
    }

    public Category? TaskCategory{
        get => _taskCategory;
        set
        {
            if (_taskCategory== value) return;
            _taskCategory= value;
            OnPropertyChanged();
        }
    }

    public Category? SelectedCategory 
    {
        get => _selectedCategory;
        set
        {
            if (_selectedCategory == value) return;
            _selectedCategory = value;
            OnPropertyChanged();
        }
    }

    public Task? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (_selectedTask == value) return;
            _selectedTask = value;
            OnPropertyChanged();
        }
    }

    public Task? EditTask
    {
        get => _editTask;
        set
        {
            if (_editTask == value) return;
            _editTask = value;
            OnPropertyChanged();
        }
    }

    public Category? EditCategory
    {
        get => _editCategory;
        set
        {
            if (_editCategory == value) return;
            _editCategory = value;
            OnPropertyChanged();
        }
    }


    public bool IsEdit {
        get => _isEdit;
        set
        {
            if (_isEdit == value) return;
            _isEdit = value;
            OnPropertyChanged();
        }
    }
    public bool IsTaskEdit {
        get => _isTaskEdit;
        set
        {
            if (_isTaskEdit == value) return;
            _isTaskEdit = value;
            OnPropertyChanged();
        }
    }
    public bool IsCategoryEdit {
        get => _isCategoryEdit;
        set
        {
            if (_isCategoryEdit == value) return;
            _isCategoryEdit = value;
            OnPropertyChanged();
        }
    }

    public string? CategoryName
    {
        get => _categoryName;
        set
        {
            if (_categoryName == value) return;
            _categoryName = value;
            OnPropertyChanged();
        }
    }

    public MainWindow()
    {
        ShowTaskCommand = new RelayCommand<Task>(parameter =>
        {
            if (parameter is Task task)
                ShowTask(task);
        });
        AddTaskCommand = new RelayCommand(AddTask);
        SaveTaskCommand = new RelayCommand(SaveTask);
        DeleteTaskCommand  = new RelayCommand(DeleteTask);
        ClearTaskPriorityCommand = new RelayCommand(ClearTaskPriority);

        ShowCategoryCommand = new RelayCommand<Category>(parameter =>
        {
            if (parameter is Category category)
                ShowCategory(category);
        });       
        SaveCategoryCommand = new RelayCommand(SaveCategory);
        DeleteCategoryCommand  = new RelayCommand(DeleteCategory);
        ClearCategoryPriorityCommand = new RelayCommand(ClearCategoryPriority); 

        AddCategoryCommand = new RelayCommand(AddCategory);

        InitializeComponent();

        TaskCategory = Categories[0];

        DataContext = this;
    }

    private List<string> ParseTags(string? input)
    {
        // if (string.IsNullOrWhiteSpace(input))
        //     return new List<string>();
        // return input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        return [];
    }

    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(TaskName))
            return;

        if (TaskCategory == null)
            return;

        var task = new Task(GetNextTaskId(), TaskName, DateTime.Now)
        {
            Category = TaskCategory
        };
        Tasks.Add(task);

        TaskName = "";
    }

    private void ShowTask(Task task)
    {
        SelectedTask = task;
        EditTask = new Task(SelectedTask);

        SetMode(Mode.TASK_EDIT);
    }

    private void SaveTask()
    {
        if (SelectedTask == null || EditTask == null)
            return;

        var index = Tasks.IndexOf(SelectedTask);
        if (index < 0)
            return;

        var category = Categories.FirstOrDefault(c => c.Id == EditTask.Category?.Id);

        Tasks[index] = new Task(
            EditTask.Id,
            EditTask.Name,
            EditTask.CreatedAt,
            EditTask.IsCompleted,
            EditTask.Description,
            category,
            EditTask.DueDate,
            EditTask.Priority,
            EditTask.Tags);

        reset();
    }

    private void DeleteTask()
    {
        if (SelectedTask == null) 
            return;
        Tasks.Remove(SelectedTask);
        reset();
    }

    private void ClearTaskPriority()
    {
        EditTask?.Priority = null;
    }

    private void ShowCategory(Category category)
    {
        SelectedCategory = category;
        EditCategory = new Category(SelectedCategory); 

        SetMode(Mode.CATEGORY_EDIT);
    }

    private void DeleteCategory()
    {
        if (SelectedCategory == null || Categories.Count == 1 || SelectedCategory == Categories[0])
        {
            return; // We must have atleast one category
        }

        foreach (var t in Tasks.Where(t => t.Category == _selectedCategory))
        {
            t.Category = Categories[0];
        }

        Categories.Remove(SelectedCategory);
        reset();
    }
    private void SaveCategory()
    {
        if (SelectedCategory == null || EditCategory == null)
            return;

        var oldCategory = SelectedCategory;
        var index = Categories.IndexOf(oldCategory);

        if (index < 0)
            return;

        var updatedCategory = new Category(EditCategory);
        Categories[index] = updatedCategory;

        for (var i = 0; i < Tasks.Count; i++)
        {
            if (Tasks[i].Category != oldCategory)
                continue;

            var updatedTask = new Task(Tasks[i])
            {
                Category = updatedCategory
            };

            Tasks[i] = updatedTask;
        }

        reset();
    }
    private void ClearCategoryPriority()
    {
        EditCategory?.Priority = null;
    }

    private void reset()
    {
        SelectedTask = null;
        SelectedCategory = null;

        EditTask = null;
        EditCategory = null;

        SetMode(Mode.NO_EDIT);
    }

    private void SetMode(Mode mode)
    {
        switch (mode)
        {
            case Mode.NO_EDIT:
            {
                IsEdit = false;
                IsCategoryEdit = false;
                IsTaskEdit = false;
                return;
            }
            case Mode.CATEGORY_EDIT:
            {
                IsEdit = true;
                IsCategoryEdit = true;
                IsTaskEdit = false;
                return;
            }
            case Mode.TASK_EDIT:
            {
                IsEdit = true;
                IsCategoryEdit = false;
                IsTaskEdit = true;
                return;
            }
        }
    }

    private void AddCategory()
    {
        if (string.IsNullOrWhiteSpace(CategoryName))
        {
            return;
        }

        var category = new Category(GetNextCategoryId(), CategoryName);
        Categories.Add(category);
        CategoryName = "";
    }

    public new event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    private int GetNextTaskId()
    {
        return Tasks.Count == 0 ? 0 : Tasks.Max(t => t.Id) + 1;
    }

    private int GetNextCategoryId()
    {
        return Categories.Count == 0 ? 0 : Categories.Max(c => c.Id) + 1;
    }

    private string? _taskName;
    private Category? _taskCategory;

    private Task? _selectedTask;

    private Category? _selectedCategory;

    private Task? _editTask;
    private Category? _editCategory;

    private bool _isEdit;
    private bool _isCategoryEdit;
    private bool _isTaskEdit; 

    private string? _categoryName;
}