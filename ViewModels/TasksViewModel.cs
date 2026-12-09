using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using i_Calendar.Views;
using System.Collections.ObjectModel;
using TasksSync.Core.CalDav;
using TasksSync.Core.Models;
using TasksSync.Core.Storage;
using TasksSync.Core.Sync;

namespace i_Calendar.ViewModels;

public partial class TasksViewModel : ObservableObject
{
    private readonly IDatabase _db;
    private readonly SyncCoordinator _coordinator;

    public TasksViewModel(IDatabase db, SyncCoordinator coordinator)
    {
        _db = db;
        _coordinator = coordinator;

        _coordinator.SyncCompleted += OnSyncCompleted;
    }

    public ObservableCollection<TaskItem> Overdue { get; } = new();
    public ObservableCollection<TaskItem> Today { get; } = new();
    public ObservableCollection<TaskItem> ThisWeek { get; } = new();
    public ObservableCollection<TaskItem> Later { get; } = new();
    public ObservableCollection<TaskItem> NoDue { get; } = new();

    public bool HasOverdue => Overdue.Count > 0;
    public bool HasToday => Today.Count > 0;
    public bool HasThisWeek => ThisWeek.Count > 0;
    public bool HasLater => Later.Count > 0;
    public bool HasNoDue => NoDue.Count > 0;

    public bool HasAny => Overdue.Count + Today.Count + ThisWeek.Count
                        + Later.Count + NoDue.Count > 0;

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    public void Load()
    {
        Overdue.Clear(); Today.Clear(); ThisWeek.Clear();
        Later.Clear(); NoDue.Clear();

        var now = DateTime.Now;
        var todayStart = now.Date;
        var tomorrow = todayStart.AddDays(1);
        var weekEnd = tomorrow.AddDays(7);
        var monthEnd = todayStart.AddMonths(1);

        foreach (var t in _db.GetAllTasks().Where(t => !t.IsDone && t.Status != SyncStatus.LocalDeleted))
        {
<<<<<<< Updated upstream
            Title = "Новая задача",
            DueUtc = DateTime.UtcNow.AddHours(1)
        };
        task.Status = SyncStatus.LocalChanged;
        _db.SaveTask(task);
        Load();
=======
            if (t.DueUtc is null) { NoDue.Add(t); continue; }

            var due = t.DueUtc.Value.ToLocalTime();

            if (due < now) Overdue.Add(t);
            else if (due < tomorrow) Today.Add(t);
            else if (due < weekEnd) ThisWeek.Add(t);
            else if (due < monthEnd) Later.Add(t);
        }

        OnPropertyChanged(nameof(HasOverdue)); OnPropertyChanged(nameof(HasToday));
        OnPropertyChanged(nameof(HasThisWeek)); OnPropertyChanged(nameof(HasLater));
        OnPropertyChanged(nameof(HasNoDue)); OnPropertyChanged(nameof(HasAny));
>>>>>>> Stashed changes
    }

    private void OnSyncCompleted(SyncResult? result)
    {
        // SyncCompleted приходит из фонового потока — UI трогаем только из главного
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StatusMessage = result is null
                ? "Синхронизация не выполнена"
                : $"Синхронизировано: получено {result.PulledFromServer + result.UpdatedFromServer}, отправлено {result.PushedToServer}";
            Load();
        });
    }

    [RelayCommand]
    private async Task RunSyncAsync()
    {
        IsBusy = true;
        try
        {
            await _coordinator.SyncNowAsync();
        }
        catch (TaskCanceledException)
        {
            StatusMessage = "Сервер не ответил (таймаут)";
        }
        catch (InvalidOperationException ex)
        {
            StatusMessage = ex.Message;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка синхронизации: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenAsync(TaskItem? item)
    {
        var page = new TaskEditPage(new TaskEditViewModel(_db, _coordinator, item));
        await Shell.Current.Navigation.PushAsync(page);
    }

}
