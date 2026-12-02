using i_Calendar.ViewModels;
using i_Calendar.Views;
using Microsoft.Extensions.Logging;
using TasksSync.Core.CalDav;
using TasksSync.Core.Storage;
using TasksSync.Core.Sync;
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

            // Задачи: ViewModel как singleton — она держит общий список и статус синхронизации
            builder.Services.AddSingleton<TasksViewModel>();
            builder.Services.AddTransient<TasksPage>();

            // CalDAV и синхронизация
            builder.Services.AddSingleton<ICalendarProvider, CalDavProvider>();
            builder.Services.AddSingleton<SyncEngine>();

            // Аккаунт: экран настроек синхронизации
            builder.Services.AddTransient<AccountViewModel>();
            builder.Services.AddTransient<AccountPage>();

            return builder.Build();
        }
    }
}
