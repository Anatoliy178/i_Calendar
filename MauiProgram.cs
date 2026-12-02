using i_Calendar.ViewModels;
using i_Calendar.Views;
using Microsoft.Extensions.Logging;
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


            return builder.Build();
        }
    }
}
