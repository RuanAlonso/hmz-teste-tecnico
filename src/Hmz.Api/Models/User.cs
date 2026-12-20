namespace Hmz.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Job { get; set; }
    public string? Avatar { get; set; }
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
}
