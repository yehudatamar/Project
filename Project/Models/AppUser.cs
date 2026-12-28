namespace Project.Models;

public class AppUser
{
    public string UserEmail { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;

    public bool IsAdmin { get; set; } = false;
}