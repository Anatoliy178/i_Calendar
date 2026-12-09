namespace i_Calendar.Services;

public class SoundService
{
#if WINDOWS
    private static Windows.Media.Playback.MediaPlayer? _player;
#endif
#if ANDROID
    private static Android.Media.MediaPlayer? _player;
#endif

    public Task PlayAsync()
    {
        var saved = Preferences.Get("reminder_sound", "Системный: Exclamation");

        // «Системный» на Windows — штатный сигнал Exclamation из C:\Windows\Media
        string? path = saved == "Системный: Exclamation"
            ? System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                "Media", "Windows Exclamation.wav")
            : saved;

#if WINDOWS
        if (path is not null && File.Exists(path))
        {
            _player = new Windows.Media.Playback.MediaPlayer
            {
                Source = Windows.Media.Core.MediaSource.CreateFromUri(new Uri(path))
            };
            _player.Play();
        }
#endif

#if ANDROID
        if (path is not null && File.Exists(path))
        {
            var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity
                          ?? Android.App.Application.Context;
            _player = new Android.Media.MediaPlayer();
            _player.SetDataSource(path);
            _player.Prepare();
            _player.Start();
        }
        else if (saved == "Системный: Exclamation")
        {
            var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity
                          ?? Android.App.Application.Context;
            var uri = Android.Media.RingtoneManager.GetDefaultUri(Android.Media.RingtoneType.Notification);
            Android.Media.RingtoneManager.GetRingtone(context, uri)?.Play();
        }
#endif

        return Task.CompletedTask;
    }
}
