namespace i_Calendar
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.TasksPage), typeof(Views.TasksPage));          
            Routing.RegisterRoute(nameof(Views.AccountPage), typeof(Views.AccountPage));

        }
    }
}
