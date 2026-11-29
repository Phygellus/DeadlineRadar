using System.ComponentModel.DataAnnotations;

namespace DeadlineRadar.Models;

public class Course
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string CourseCode { get; set; } = string.Empty;

    [MaxLength(200)]
    public string CourseName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Instructor { get; set; }

    [MaxLength(50)]
    public string? Room { get; set; }

    // JSONB: [{"Day":"Monday","Start":"09:00","End":"10:30"}]
    public string? ScheduleJson { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DeadlineItem> Deadlines { get; set; } = new List<DeadlineItem>();
}