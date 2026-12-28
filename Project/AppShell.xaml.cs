using Project.ViewModels;

namespace Project;

public partial class AppShell : Shell
{
    public AppShell(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // רישום הנתיבים למסכים
        //Routing.RegisterRoute(nameof(view.SignInPage), typeof(view.SignInPage));
        //Routing.RegisterRoute(nameof(view.SignUpPage), typeof(view.SignUpPage));

        Routing.RegisterRoute(nameof(view.AccountPage), typeof(view.AccountPage));
        Routing.RegisterRoute(nameof(view.AdminPage), typeof(view.AdminPage));
    }
}