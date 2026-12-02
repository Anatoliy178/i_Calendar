namespace i_Calendar.Views;

public partial class TasksPage : ContentPage
{
    public TasksPage(ViewModels.TasksViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        Appearing += (_, _) => vm.LoadCommand.Execute(null);
    }
}
