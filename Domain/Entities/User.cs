using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shortly.Domain.Entities;

/// <summary>
/// The User Class.
/// </summary>

[Table("users")]
public class User
{
    [Key]
    public long Id { get; private set;}

    [Required]
    [MaxLength(320)]
    public string Email { get; private set;} = null!;
    
    [Required]
    [MaxLength(100)]
    public string Password { get; set;} = null!;

    public ICollection<Link> Links {get; private set;} = new List<Link>();
    private User()
    {
        // Required by EF Core.
    }
    public User(string email, string password)
    {
        Email = string.IsNullOrWhiteSpace(email)
            ? throw new ArgumentException("Email is required", nameof(email))
            : email.Trim();

        Password = string.IsNullOrWhiteSpace(password)
            ? throw new ArgumentException("Password is required", nameof(password))
            : password;
    }
}