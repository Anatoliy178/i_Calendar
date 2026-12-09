using i_Calendar.Services;
using i_Calendar.ViewModels;
using i_Calendar.Views;
using Microsoft.Extensions.Logging;
<<<<<<< Updated upstream
=======
using TasksSync.Core.CalDav;
using TasksSync.Core.Models;
>>>>>>> Stashed changes
using TasksSync.Core.Storage;
using Path = System.IO.Path;


namespace i_Calendar
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Хранилище: Core получает готовый путь, платформенную папку даёт MAUI
            builder.Services.AddSingleton<IDatabase>(sp =>
                new SQLiteDatabase(
                    Path.Combine(FileSystem.AppDataDirectory, "tasksync.db3")));

            // ViewModel и первый экран
            builder.Services.AddSingleton<ViewModels.TasksViewModel>();
            builder.Services.AddTransient<Views.TasksPage>();

            builder.Services.AddTransient<TasksPage>();
            builder.Services.AddTransient<TasksViewModel>();

<<<<<<< Updated upstream
=======
            // CalDAV и синхронизация
            builder.Services.AddSingleton<ICalendarProvider, CalDavProvider>();
            builder.Services.AddSingleton<SyncEngine>();
            builder.Services.AddSingleton<SyncCoordinator>(sp =>
                new SyncCoordinator(
                    sp.GetRequiredService<SyncEngine>(),
                    BuildAccountAsync));

            // Аккаунт: экран настроек синхронизации
            builder.Services.AddTransient<AccountViewModel>();
            builder.Services.AddTransient<AccountPage>();
>>>>>>> Stashed changes

            // Звуковое напоминание при сроке исполнения задачи
            builder.Services.AddSingleton<ReminderService>();
            builder.Services.AddSingleton<SoundService>();

            return builder.Build();
        }

        // Сборка аккаунта: сохранённый сервер/логин + пароль из SecureStorage
        public static async Task<Account?> BuildAccountAsync()
        {
            var db = App.Services.GetRequiredService<IDatabase>();
            var saved = db.GetAccounts().FirstOrDefault();
            if (saved is null) return null;

            var password = await SecureStorage.GetAsync(Secrets.PasswordKey) ?? "";
            if (string.IsNullOrEmpty(password)) return null;

            return new Account
            {
                ServerUrl = saved.ServerUrl,
                Username = saved.Username,
                PasswordOrEmpty = password
            };
        }
    }
}
