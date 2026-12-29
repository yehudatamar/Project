namespace Project.view;

public partial class AccountPage : ContentPage
{
	public AccountPage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var base64 = (App.Current as App)?.CurrentUser?.UserImageBase64;
        if (!string.IsNullOrEmpty(base64))
        {
            byte[] bytes = Convert.FromBase64String(base64);
            ProfileImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
    }
}