using System.Windows.Input;
using Project.view;

namespace Project.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    public bool IsAdmin => (App.Current as App)?.CurrentUser?.IsAdmin ?? false;

    public ICommand LogoutCommand { get; }
    public ICommand GoToAdminCommand { get; }

    public ICommand GoToHomeCommand { get; }

    public ICommand GoToAccountCommand { get; }
    public AppShellViewModel()
    {
        LogoutCommand = new Command(Logout);
        GoToAdminCommand = new Command(GoToAdmin); // <-- שורה חדשה
        GoToHomeCommand = new Command(GoToHome);
        GoToAccountCommand = new Command(GoToAccount);
    }

    private async void GoToAdmin(object obj)
    {
        await Shell.Current.GoToAsync(nameof(AdminPage));
    }

    private void Logout(object obj)
    {
        (App.Current as App)!.CurrentUser = null;
        OnPropertyChanged(nameof(IsAdmin));

        MainThread.BeginInvokeOnMainThread(() =>
        {
            Application.Current.Windows[0].Page = new NavigationPage(new SignInPage());
        });
    }

    private async void GoToHome(object obj)
    {
        await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
    }

    private async void GoToAccount(object obj)
    {
        await Shell.Current.GoToAsync($"//{nameof(AccountPage)}");
    }


}