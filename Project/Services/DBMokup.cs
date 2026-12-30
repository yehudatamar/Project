using Project.Models;

namespace Project.Services;

public class DBMokup
{
    private List<AppUser> _users = new List<AppUser>();

    public DBMokup()
    {
        _users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "admin", IsAdmin = true });
        _users.Add(new AppUser { UserEmail = "user1@mail.com", UserPassword = "pass1" });
        _users.Add(new AppUser { UserEmail = "user2@mail.com", UserPassword = "pass2" });
    }

    public bool IsExist(string uEmail, string uPass)
    {
        return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
    }

    public AppUser? GetUser(string userEmail)
    {
        return _users.FirstOrDefault(u => u.UserEmail == userEmail);
    }
    public void Insert(AppUser user)
    {
        _users.Add(user);
    }
}