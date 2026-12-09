using i_Calendar.ViewModels;
using TasksSync.Core.Models;

namespace i_Calendar.Views;

public partial class TaskEditPage : ContentPage
{
    public TaskEditPage(TaskEditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
