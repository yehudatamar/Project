namespace Project;

public partial class App : Application
{
    public Models.AppUser? CurrentUser { get; set; } = null;
    //public AppUser ? CurrentUser { get ; set ; } מהמצגת - SignIn Navigation Workout
    public string? TempUserImageBase64 { get; set; }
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