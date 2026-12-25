using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using KuroCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public ICommand ShowAllCommand { get; }
    public ICommand CloseCommand { get; }

    public string? TaskName
    {
        get => _taskName;
        set
        {
            if (_taskName == value) return;
            _taskName = value;
            OnPropertyChanged();
            RefreshCanExecute();
        }
    }

    public Category? TaskCategory{
        get => _taskCategory;
        set
        {
            if (_taskCategory== value) return;
            _taskCategory= value;
            OnPropertyChanged();
            RefreshCanExecute();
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

    public Category? FilterCategory
    {
        get => _filterCategory;
        set
        {
            if (_filterCategory == value) return;
            _filterCategory = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsAllSelected));
            OnPropertyChanged(nameof(VisibleTasks));
        }
    }

    public bool IsAllSelected => FilterCategory == null;

    public List<Task> VisibleTasks => FilterCategory == null
        ? Tasks.ToList()
        : Tasks.Where(t => t.Category == FilterCategory).ToList();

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
            OnPropertyChanged(nameof(EditTaskName));
            RefreshCanExecute();
        }
    }

    public string? EditTaskName
    {
        get => _editTask?.Name;
        set
        {
            if (_editTask == null || _editTask.Name == value) return;
            _editTask.Name = value ?? "";
            OnPropertyChanged();
            RefreshCanExecute();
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
            OnPropertyChanged(nameof(EditCategoryName));
            RefreshCanExecute();
        }
    }

    public string? EditCategoryName
    {
        get => _editCategory?.Name;
        set
        {
            if (_editCategory == null || _editCategory.Name == value) return;
            _editCategory.Name = value ?? "";
            OnPropertyChanged();
            RefreshCanExecute();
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
            RefreshCanExecute();
        }
    }

    public new event PropertyChangedEventHandler? PropertyChanged;

    public MainWindow()
    {
        ShowTaskCommand = new RelayCommand<Task>(parameter =>
        {
            if (parameter is Task task)
                ShowTask(task);
        });
        AddTaskCommand = new RelayCommand(AddTask, () => !string.IsNullOrWhiteSpace(TaskName) && TaskCategory != null);
        SaveTaskCommand = new RelayCommand(SaveTask, () => !string.IsNullOrWhiteSpace(EditTask?.Name));
        DeleteTaskCommand  = new RelayCommand(DeleteTask);
        ClearTaskPriorityCommand = new RelayCommand(ClearTaskPriority);

        ShowCategoryCommand = new RelayCommand<Category>(parameter =>
        {
            if (parameter is Category category)
                ShowCategory(category);
        });       
        SaveCategoryCommand = new RelayCommand(SaveCategory, () => !string.IsNullOrWhiteSpace(EditCategory?.Name));
        DeleteCategoryCommand  = new RelayCommand(DeleteCategory);
        ClearCategoryPriorityCommand = new RelayCommand(ClearCategoryPriority); 

        AddCategoryCommand = new RelayCommand(AddCategory, () => !string.IsNullOrWhiteSpace(CategoryName));
        ShowAllCommand = new RelayCommand(ShowAll);
        CloseCommand = new RelayCommand(reset);

        InitializeComponent();

        TaskCategory = Categories[0];

        DataContext = this;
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
        RefreshTasks();

        TaskName = "";
        TaskInput.Focus();
    }

    private void ShowTask(Task task)
    {
        SelectedTask = task;
        EditTask = new Task(SelectedTask);
        EditTask.Category = Categories.FirstOrDefault(c => c.Id == SelectedTask.Category?.Id);

        SetMode(Mode.TASK_EDIT);
    }

    private void SaveTask()
    {
        if (SelectedTask == null || EditTask == null)
            return;

        if (string.IsNullOrWhiteSpace(EditTask.Name))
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

        RefreshTasks();
        reset();
    }

    private async void DeleteTask()
    {
        if (SelectedTask == null) 
            return;

        if (!await Confirm("Delete this task?"))
            return;

        Tasks.Remove(SelectedTask);
        RefreshTasks();
        reset();
    }

    private void ClearTaskPriority()
    {
        if (EditTask == null)
            return;

        EditTask = new Task(EditTask) { Priority = null };
    }

    private void ShowAll()
    {
        FilterCategory = null;
        reset();
    }

    private void ShowCategory(Category category)
    {
        SelectedCategory = category;
        EditCategory = new Category(SelectedCategory); 
        FilterCategory = category;

        SetMode(Mode.CATEGORY_EDIT);
    }

    private async void DeleteCategory()
    {
        if (SelectedCategory == null || Categories.Count == 1 || SelectedCategory == Categories[0])
        {
            return; // We must have atleast one category
        }

        if (!await Confirm("Delete this category? Its tasks will move to General."))
            return;

        var deleted = SelectedCategory;
        var fallback = Categories[0];

        if (TaskCategory == deleted)
            TaskCategory = fallback;

        if (FilterCategory == deleted)
            FilterCategory = null;

        for (var i = 0; i < Tasks.Count; i++)
        {
            if (Tasks[i].Category != deleted)
                continue;

            Tasks[i] = new Task(Tasks[i]) { Category = fallback };
        }

        Categories.Remove(deleted);
        reset();
        RefreshTasks();
    }
    private void SaveCategory()
    {
        if (SelectedCategory == null || EditCategory == null)
            return;

        if (string.IsNullOrWhiteSpace(EditCategory.Name))
            return;

        var oldCategory = SelectedCategory;
        var index = Categories.IndexOf(oldCategory);

        if (index < 0)
            return;

        var updatedCategory = new Category(EditCategory);
        var wasTaskCategory = TaskCategory == oldCategory;
        var wasFilterCategory = FilterCategory == oldCategory;

        Categories[index] = updatedCategory;

        if (wasTaskCategory)
            TaskCategory = updatedCategory;

        if (wasFilterCategory)
            FilterCategory = updatedCategory;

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
        RefreshTasks();
    }
    private void ClearCategoryPriority()
    {
        if (EditCategory == null)
            return;

        EditCategory = new Category(EditCategory) { Priority = null };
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

    private async System.Threading.Tasks.Task<bool> Confirm(string message)
    {
        var confirmed = false;
        var dialog = new Window
        {
            Title = "Confirm",
            Width = 320,
            Height = 160,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var deleteButton = new Button { Content = "Delete", HorizontalAlignment = HorizontalAlignment.Right };
        var cancelButton = new Button { Content = "Cancel" };
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
            Children = { cancelButton, deleteButton }
        };

        cancelButton.Click += (_, _) => dialog.Close();
        deleteButton.Click += (_, _) => { confirmed = true; dialog.Close(); };

        dialog.Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                buttons
            }
        };

        await dialog.ShowDialog(this);
        return confirmed;
    }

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

    private void RefreshTasks()
    {
        OnPropertyChanged(nameof(VisibleTasks));
    }

    private void RefreshCanExecute()
    {
        (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (AddCategoryCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (SaveCategoryCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    private string? _taskName;
    private Category? _taskCategory;
    private Category? _filterCategory;

    private Task? _selectedTask;

    private Category? _selectedCategory;

    private Task? _editTask;
    private Category? _editCategory;

    private bool _isEdit;
    private bool _isCategoryEdit;
    private bool _isTaskEdit; 

    private string? _categoryName;
}