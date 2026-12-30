using System;
using System.Collections.ObjectModel;
using Kuro.Models;

namespace Kuro.Services;

public interface IWorkspaceService
{
    ReadOnlyObservableCollection<CategoryModel> Categories { get; }
    ReadOnlyObservableCollection<PriorityModel> Priorities { get; }
    ReadOnlyObservableCollection<TaskModel> Tasks { get; }

    TaskModel AddTask(string name, CategoryModel category);
    CategoryModel AddCategory(string name);
    bool SaveTask(TaskModel task);
    bool DeleteTask(int taskId);
    bool SaveCategory(CategoryModel category);
    bool DeleteCategory(int categoryId);
}
