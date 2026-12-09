using i_Calendar.ViewModels;

namespace i_Calendar.Views
{
    public partial class AccountPage : ContentPage
    {
        public AccountPage(ViewModels.AccountViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

            protected override async void OnAppearing()
            {
                base.OnAppearing();

                if (BindingContext is AccountViewModel vm)
                    await vm.LoadCommand.ExecuteAsync(null);
            }

    }
}

