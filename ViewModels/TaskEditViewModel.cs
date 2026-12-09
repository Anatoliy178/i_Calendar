using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TasksSync.Core.Models;
using TasksSync.Core.Storage;
using TasksSync.Core.Sync;

namespace i_Calendar.ViewModels;

public partial class TaskEditViewModel : ObservableObject
{
    private readonly IDatabase _db;
    private readonly SyncCoordinator _coordinator;
    private TaskItem _task = new();

    // при создании придёт null — работаем с новым объектом
    public TaskEditViewModel(IDatabase db, SyncCoordinator coordinator, TaskItem? task = null)
    {
        _db = db;
        _coordinator = coordinator;
        _task = task ?? new TaskItem();

        Title = _task.Title;
        Notes = _task.Notes ?? "";

        var local = _task.DueUtc?.ToLocalTime() ?? DateTime.Now.Date.AddDays(1).AddHours(9);
        DueDate = local.Date;
        DueTime = local.TimeOfDay;
        HasDue = _task.DueUtc is not null;
    }

    [ObservableProperty]
    public partial string Title { get; set; } = "";

    [ObservableProperty]
    public partial string Notes { get; set; } = "";

    [ObservableProperty]
    public partial DateTime DueDate { get; set; }

    [ObservableProperty]
    public partial TimeSpan DueTime { get; set; }

    [ObservableProperty]
    public partial bool HasDue { get; set; }

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "";

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            StatusMessage = "Введите название задачи";
            return;
        }

        IsBusy = true;
        try
        {
            _task.Title = Title.Trim();
            _task.Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim();
            _task.DueUtc = HasDue
                ? DateTime.SpecifyKind(DueDate.Date + DueTime, DateTimeKind.Local).ToUniversalTime()
                : null;

            // уже синхронизированная задача помечается к отправке при следующем синке
            if (_task.Status is SyncStatus.Fresh or SyncStatus.ServerNew)
                _task.Status = SyncStatus.LocalChanged;

            _db.SaveTask(_task);

            await Shell.Current.GoToAsync("..");
            _coordinator.ScheduleSync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Удалить задачу?", Title, "Удалить", "Отмена");
        if (!confirmed) return;

        IsBusy = true;
        try
        {
            _task.Status = SyncStatus.LocalDeleted;
            _db.SaveTask(_task);   // помечаем — SyncEngine удалит на сервере при синке

            await Shell.Current.GoToAsync("..");
            _coordinator.ScheduleSync();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
