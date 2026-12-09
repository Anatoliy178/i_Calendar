using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TasksSync.Core.CalDav;
using TasksSync.Core.Models;
using TasksSync.Core.Storage;
using i_Calendar.Views;
using i_Calendar.Services;
using System.Collections.ObjectModel;

namespace i_Calendar.ViewModels;

public partial class AccountViewModel : ObservableObject
{
    private readonly IDatabase _db;
    private readonly SoundService _sound;
    private readonly CalDavProvider _provider = new();
    private const string PasswordKey = Secrets.PasswordKey;

    public AccountViewModel(IDatabase db, SoundService sound)
    {
        _db = db;
        _sound = sound;

        // несекретные поля — из базы
        var saved = _db.GetAccounts().FirstOrDefault();
        if (saved != null)
        {
            Name = saved.Name;
            ServerUrl = saved.ServerUrl;
            Username = saved.Username;
        }

        LoadSounds();
        SelectedSound = Preferences.Get("reminder_sound", "Системный: Exclamation");
    }


    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string ServerUrl { get; set; } = "";

    [ObservableProperty]
    public partial string Username { get; set; } = "";

    [ObservableProperty]
    public partial string Password { get; set; } = "";

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "";

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string SelectedSound { get; set; } = "Системный: Exclamation";

    public ObservableCollection<string> SoundChoices { get; } = new();

    private void LoadSounds()

    {
        SoundChoices.Add("Системный: Exclamation");

#if WINDOWS
        var media = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Media");
        if (Directory.Exists(media))
            foreach (var f in Directory.GetFiles(media, "*.wav").Take(15))
                SoundChoices.Add(f);
#endif
    }

    // сохраняем выбор сразу при смене
    partial void OnSelectedSoundChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        Preferences.Set("reminder_sound", value);
    }



    [RelayCommand]
    private async Task PlaySoundAsync()
    {
        StatusMessage = "";
        try
        {
            var saved = Preferences.Get("reminder_sound", "Системный: Exclamation");
            StatusMessage = $"Играю: {saved}";

            await _sound.PlayAsync();

            StatusMessage = $"Играю: {saved} — команда прошла без исключений";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка звука: {ex.GetType().Name}: {ex.Message}";
        }
    }


    [RelayCommand]
    private async Task PickSoundAsync()
    {
        var file = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Выберите звук",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                [DevicePlatform.WinUI] = new[] { "*.wav", "*.mp3" },
                [DevicePlatform.Android] = new[] { "audio/*" }
            })
        });

        if (file is not null)
        {
            Preferences.Set("reminder_sound", file.FullPath);
            SelectedSound = file.FullPath;
        }
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Password = await SecureStorage.GetAsync(PasswordKey) ?? "";
    }

    [RelayCommand]
    private async Task TestAsync()
    {
        StatusMessage = "";

        if (string.IsNullOrWhiteSpace(ServerUrl))
        {
            StatusMessage = "Ошибка: пустой URL";
            return;
        }

        IsBusy = true;
        try
        {
            var account = new Account
            {
                ServerUrl = ServerUrl,
                Username = Username,
                PasswordOrEmpty = Password
            };

            await _provider.TestConnectionAsync(account);
            StatusMessage = "Соединение установлено";
        }
        catch (TaskCanceledException)
        {
            StatusMessage = "Ошибка: сервер не ответил за 15 секунд";
        }
        catch (InvalidOperationException ex)
        {
            StatusMessage = ex.Message;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Неожиданная ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(ServerUrl))
        {
            StatusMessage = "Ошибка: пустой URL";
            return;
        }

        if (!string.IsNullOrEmpty(Password))
            await SecureStorage.SetAsync(PasswordKey, Password);

        var existing = _db.GetAccounts().FirstOrDefault();
        var account = existing ?? new Account { Id = Guid.NewGuid().ToString() };

        account.Name = Name;
        account.ServerUrl = ServerUrl;
        account.Username = Username;
        account.PasswordOrEmpty = "";

        _db.SaveAccount(account);
        StatusMessage = "Аккаунт сохранён";
    }
}
