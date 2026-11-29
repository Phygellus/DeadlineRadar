using System.ComponentModel.DataAnnotations;

namespace DeadlineRadar.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(200), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? PasswordHash { get; set; } // store BCrypt hash

    [MaxLength(200)]
    public string? School { get; set; }

    [MaxLength(100)]
    public string? Program { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<DeadlineItem> Deadlines { get; set; } = new List<DeadlineItem>();
}