using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TasksSync.Core.Models;
using TasksSync.Core.Storage;

namespace i_Calendar.ViewModels;

public partial class TasksViewModel : ObservableObject
{
    private readonly IDatabase _db;

    public ObservableCollection<TaskItem> Tasks { get; } = new();

    public TasksViewModel(IDatabase db) => _db = db;

    [RelayCommand]
    private void Load()
    {
        Tasks.Clear();
        foreach (var t in _db.GetAllTasks())
            Tasks.Add(t);
    }

    [RelayCommand]
    private void AddTask()
    {
        var task = new TaskItem
        {
            Title = "Новая задача",
            DueUtc = DateTime.UtcNow.AddHours(1)
        };
        task.Status = SyncStatus.LocalChanged;
        _db.SaveTask(task);
        Load();
    }
}
