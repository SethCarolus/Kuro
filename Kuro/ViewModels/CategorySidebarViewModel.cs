using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kuro.Models;
using Kuro.Services;

namespace Kuro.ViewModels;

public partial class CategorySidebarViewModel : ViewModelBase
{
    private readonly IWorkspaceService _workspace;
    private readonly System.Action<CategoryModel> _openCategory;
    private readonly System.Action _closeEditors;
    private readonly System.Action<CategoryModel?> _filterChanged;

    public ReadOnlyObservableCollection<CategoryModel> Categories => _workspace.Categories;

    [ObservableProperty]
    private CategoryModel? _filterCategory;
    [ObservableProperty]
    private string? _categoryName;

    public bool IsAllSelected => FilterCategory is null;

    public CategorySidebarViewModel(
        IWorkspaceService workspace,
        System.Action<CategoryModel> openCategory,
        System.Action closeEditors,
        System.Action<CategoryModel?> filterChanged)
    {
        _workspace = workspace;
        _openCategory = openCategory;
        _closeEditors = closeEditors;
        _filterChanged = filterChanged;
    }

    [RelayCommand]
    private void ShowCategory(CategoryModel category)
    {
        FilterCategory = category;
        _openCategory(category);
    }

    [RelayCommand]
    private void ShowAll()
    {
        FilterCategory = null;
        _closeEditors();
    }

    [RelayCommand]
    private void AddCategory()
    {
        var name = CategoryName?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return;

        _workspace.AddCategory(name);
        CategoryName = "";
    }

    public void ClearFilter(CategoryModel category)
    {
        if (FilterCategory?.Id == category.Id)
            FilterCategory = null;
    }

    partial void OnFilterCategoryChanged(CategoryModel? value)
    {
        OnPropertyChanged(nameof(IsAllSelected));
        _filterChanged(value);
    }
}
