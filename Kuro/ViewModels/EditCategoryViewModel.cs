using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kuro.Models;
using Kuro.Services;

namespace Kuro.ViewModels;

public partial class EditCategoryViewModel : ViewModelBase
{
    private readonly IWorkspaceService _workspace;
    private readonly System.Action _close;
    private readonly System.Action<CategoryModel> _categoryDeleted;

    public ReadOnlyObservableCollection<PriorityModel> Priorities => _workspace.Priorities;
    public bool CanDeleteCategory =>
        SelectedCategory is not null
        && _workspace.Categories.Count > 1
        && _workspace.Categories[0].Id != SelectedCategory.Id;

    [ObservableProperty]
    private CategoryModel? _selectedCategory;
    [ObservableProperty]
    private CategoryModel? _editCategory;

    public EditCategoryViewModel(
        IWorkspaceService workspace,
        System.Action close,
        System.Action<CategoryModel> categoryDeleted)
    {
        _workspace = workspace;
        _close = close;
        _categoryDeleted = categoryDeleted;
        ((INotifyCollectionChanged)_workspace.Categories).CollectionChanged += OnCategoriesChanged;
    }

    public void Open(CategoryModel category)
    {
        SelectedCategory = category;
        EditCategory = new CategoryModel(category)
        {
            Priority = category.Priority is null
                ? null
                : _workspace.Priorities.FirstOrDefault(priority => priority.Id == category.Priority.Id)
        };
        OnPropertyChanged(nameof(CanDeleteCategory));
    }

    public void Close()
    {
        SelectedCategory = null;
        EditCategory = null;
        OnPropertyChanged(nameof(CanDeleteCategory));
    }

    [RelayCommand]
    private void CloseEditor() => _close();

    [RelayCommand]
    private void SaveCategory()
    {
        if (EditCategory is null || string.IsNullOrWhiteSpace(EditCategory.Name))
            return;

        EditCategory.Name = EditCategory.Name.Trim();
        if (_workspace.SaveCategory(EditCategory))
            _close();
    }

    [RelayCommand]
    private void DeleteCategory()
    {
        if (SelectedCategory is not null
            && _workspace.DeleteCategory(SelectedCategory.Id))
        {
            _categoryDeleted(SelectedCategory);
        }
    }

    [RelayCommand]
    private void ClearCategoryPriority()
    {
        if (EditCategory is not null)
            EditCategory.Priority = null;
    }

    partial void OnSelectedCategoryChanged(CategoryModel? value) =>
        OnPropertyChanged(nameof(CanDeleteCategory));

    private void OnCategoriesChanged(object? sender, NotifyCollectionChangedEventArgs args) =>
        OnPropertyChanged(nameof(CanDeleteCategory));
}
