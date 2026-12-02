namespace i_Calendar;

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

    }
}
