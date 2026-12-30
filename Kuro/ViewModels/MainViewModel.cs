using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kuro.Models;
using Kuro.Services;

namespace Kuro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public CategorySidebarViewModel CategorySidebar { get; }
    public TaskListViewModel TaskList { get; }
    public EditTaskViewModel TaskEditor { get; }
    public EditCategoryViewModel CategoryEditor { get; }

    [ObservableProperty]
    private bool _isEdit;
    [ObservableProperty]
    private bool _isCategoryEdit;

    public MainViewModel()
        : this(new WorkspaceService())
    {
    }

    public MainViewModel(IWorkspaceService workspace)
    {
        TaskList = new TaskListViewModel(workspace, OpenTask);
        CategorySidebar = new CategorySidebarViewModel(workspace, OpenCategory, CloseEditors, OnFilterCategoryChanged);
        TaskEditor = new EditTaskViewModel(workspace, CloseEditors);
        CategoryEditor = new EditCategoryViewModel(workspace, CloseEditors, OnCategoryDeleted);
    }

    [RelayCommand]
    private void Reset() => CloseEditors();

    private void OpenTask(TaskModel task)
    {
        CategoryEditor.Close();
        TaskEditor.Open(task);
        IsCategoryEdit = false;
        IsEdit = true;
    }

    private void OpenCategory(CategoryModel category)
    {
        TaskEditor.Close();
        TaskList.FilterCategory = category;
        CategoryEditor.Open(category);
        IsCategoryEdit = true;
        IsEdit = true;
    }

    private void OnCategoryDeleted(CategoryModel category)
    {
        TaskList.OnCategoryDeleted(category);
        CategorySidebar.ClearFilter(category);
        CloseEditors();
    }

    private void OnFilterCategoryChanged(CategoryModel? category)
    {
        TaskList.FilterCategory = category;
        if (category is null)
            CloseEditors();
    }

    private void CloseEditors()
    {
        TaskEditor.Close();
        CategoryEditor.Close();
        IsCategoryEdit = false;
        IsEdit = false;
    }
}
