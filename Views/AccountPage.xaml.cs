namespace i_Calendar.Views;

public partial class AccountPage : ContentPage
{
    public AccountPage(ViewModels.AccountViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
