using System.ComponentModel.DataAnnotations;

public class User
{
    public Guid id { get; set; }
    [Required, EmailAddress]
    public string Email { get; set; } = String.Empty;
    public string UserName { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; }

    public string Role { get; set; } = "User";
}