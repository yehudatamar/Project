namespace Project.Models;

public class AppUser
{
    public string UserEmail { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;

    public bool IsAdmin { get; set; } = false;

    public string ProfileImagePath { get; set; } = string.Empty; // <-- pic 
    public string? UserImageBase64 { get; set; } // <-- pic 

    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserMobile { get; set; }
}