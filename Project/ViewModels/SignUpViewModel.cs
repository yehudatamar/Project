using CommunityToolkit.Mvvm.ComponentModel;
using Project.Helpers;
using Project.Services;
using System.Windows.Input;
using Project.view; // I ADDED THAT BECAUSE OF MAINPAGE LINE 175 

namespace Project.ViewModels;

public class SignUpViewModel : ObservableObject
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _mobile = string.Empty;
    private bool _entryAsPassword = true;
    private string _passwordIconCode = FontHelper.CLOSED_EYE_ICON;

    private readonly DBMokup _db;

    // --- Commands ---
    public ICommand ShowPasswordCommand { get; }
    public ICommand SignUpCommand { get; }
    public ICommand SignInCommand { get; }

    // --- Properties עבור Data Binding ---

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (_firstName != value)
            {
                _firstName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute(); // מעדכן אם כפתור הרשמה פעיל
            }
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (_lastName != value)
            {
                _lastName = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string UserEmail
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string Mobile
    {
        get => _mobile;
        set
        {
            if (_mobile != value)
            {
                _mobile = value;
                OnPropertyChanged();
                (SignUpCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }

    // --- הבנאי (Constructor) ---

    public SignUpViewModel()
    {
        _db = new DBMokup();

        ShowPasswordCommand = new Command(TogglePasswordButton);
        SignUpCommand = new Command(SignUp, Validate);
        SignInCommand = new Command(ExecuteSignIn);

        if ((App.Current as App)!.IsDebugMode)
        {
            FirstName = "Tamar";
            LastName = "Yehuda";
            UserEmail = "hello@com.gmail";
            UserPassword = "123456";
            Mobile = "0527032255";

        }
    }

    private void TogglePasswordButton()
    {
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;
        else
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;

        EntryAsPassword = !EntryAsPassword;
    }

    // בדיקת תקינות כל השדות (תנאי להפעלת כפתור הרשמה)
    private bool Validate()
    {
        var fnameOK = !string.IsNullOrEmpty(FirstName);
        var lnameOK = !string.IsNullOrEmpty(LastName);
        var emailOK = !string.IsNullOrEmpty(UserEmail) && UserEmail.Contains("@") && UserEmail.Contains(".");
        var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword.Length > 5;
        var mobileOK = !string.IsNullOrEmpty(Mobile) && Mobile.Length == 10;

        return fnameOK && lnameOK && emailOK && passOK && mobileOK;
    }

    private async void SignUp()
    {
        var app = (App.Current as App)!;

        // 1. יצירת משתמש חדש עם כל הפרטים (כולל התמונה שכבר עשית)
        var newUser = new Models.AppUser
        {
            FirstName = this.FirstName,
            LastName = this.LastName,
            UserEmail = this.UserEmail,
            UserPassword = this.UserPassword,
            UserMobile = this.Mobile,
            IsAdmin = false, // משתמש חדש שנרשם הוא לא מנהל
            UserImageBase64 = app.TempUserImageBase64
        };

        // 2. הוספת המשתמש ל-DBMokup (זה מה שהיה חסר)
        _db.Insert(newUser);

        // 3. שמירת המשתמש כ-CurrentUser
        app.CurrentUser = newUser;

        // 4. מעבר ל-AppShell
        Application.Current.Windows[0].Page = new AppShell();
    }
    private async void ExecuteSignIn()
    {
        //if (Shell.Current != null)
        //{
        //    await Shell.Current.GoToAsync("//SignInPage");
        //}
        await Application.Current.Windows[0].Page.Navigation.PopAsync();
    }
}