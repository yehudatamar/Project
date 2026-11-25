namespace Project;

public partial class App : Application
{
    public bool IsDebugMode { get; } = true; 
    public App()
    {
        InitializeComponent();

        //MainPage = new AppShell();
    }
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navPage = new NavigationPage(new view.SignInPage());
        return new Window(navPage);
    }
}