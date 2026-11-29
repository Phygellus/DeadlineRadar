using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeadlineRadar.Models.Enums;

namespace DeadlineRadar.Models;

public class DeadlineItem
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ItemType Type { get; set; }

    public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);

    [Range(1, 5)]
    public int Priority { get; set; } = 3; // 1 = highest

    public ItemStatus Status { get; set; } = ItemStatus.NotStarted;

    public int? CourseId { get; set; }
    public Course? Course { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public bool IsReminderEnabled { get; set; } = true;
    public DateTime? LastReminderSent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Computed (not mapped) — used for red highlighting
    [NotMapped]
    public bool IsOverdue => Status != ItemStatus.Completed && DueDate < DateTime.Now;
}