<<<<<<< Updated upstream
﻿namespace i_Calendar;

public partial class App : Application
{
    private readonly Views.TasksPage _tasksPage;

    public App(Views.TasksPage tasksPage)
    {
        InitializeComponent();
        _tasksPage = tasksPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
=======
﻿using TasksSync.Core.Models;
using TasksSync.Core.Sync;
using TasksSync.Core.Storage;

namespace i_Calendar
{
    public partial class App : Application
    {
        private readonly SyncCoordinator _sync;
        private readonly ReminderService _reminders;

        public App(SyncCoordinator sync, ReminderService reminders)
        {
            InitializeComponent();
            _sync = sync;
            _reminders = reminders;

            // при наступлении срока — окно напоминания + звук
            _reminders.ReminderTriggered += OnReminderTriggered;
        }

        public static IServiceProvider Services =>
            ((App)Current).Handler.MauiContext.Services;

        protected override Window CreateWindow(IActivationState? activationState) =>
            new Window(new AppShell());
>>>>>>> Stashed changes

        //protected override void OnStart()
        //{
        //    // старт фонового таймера напоминаний
        //    _ = _reminders.StartAsync();

        //    _ = _sync.SyncNowAsync(); // не тормозим старт
        //}

        //private void OnReminderTriggered(TaskItem task) =>
        //       MainThread.BeginInvokeOnMainThread(async () =>
        //{
        //        var sound = Services.GetRequiredService<Services.SoundService>();
        //        await sound.PlayAsync();
        //        await Shell.Current.DisplayAlertAsync("Срок задачи", task.Title ?? "Напоминание", "OK");
        //});


        protected override void OnSleep()
        {
            // даём до трёх секунд дописать изменения на сервер
            try
            {
                _sync.SyncNowAsync(new CancellationTokenSource(TimeSpan.FromSeconds(3)).Token)
                     .Wait(3000);
            }
            catch { /* закрытие важнее синка */ }
        }
    

    protected override void OnStart()
        {
            System.Diagnostics.Debug.WriteLine("APP: OnStart, запускаю напоминания");
            _ = _reminders.StartAsync();
            _ = _sync.SyncNowAsync();
        }

        private void OnReminderTriggered(TaskItem task) =>
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                System.Diagnostics.Debug.WriteLine($"APP: событие дошло до UI, задача '{task.Title}'");
                var sound = Services.GetRequiredService<Services.SoundService>();
                await sound.PlayAsync();
                await Shell.Current.DisplayAlertAsync("Срок задачи", task.Title ?? "Напоминание", "OK");
            });

    }
}
