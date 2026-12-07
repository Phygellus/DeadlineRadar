using System.ComponentModel.DataAnnotations;
using Supabase.Postgrest.Attributes;
using System.Text.Json.Serialization;
using Supabase.Postgrest.Models;
using DeadlineRadar.Models.Enums;

namespace DeadlineRadar.Models;

[Table("deadline_items")]
public class DeadlineItem : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("type")]
    public int Type { get; set; } // 0 Assign, 1 Quiz, 2 Exam, 3 Project

    [Column("due_date")]
    public DateTime DueDate { get; set; }

    [Column("priority")]
    public int Priority { get; set; } = 3;

    [Column("status")]
    public int Status { get; set; } // 0 NotStarted, 1 InProgress, 2 Completed, 3 Overdue

    [Column("course_id")]
    public int? CourseId { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [Column("is_reminder_enabled")]
    public bool IsReminderEnabled { get; set; } = true;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    // Not mapped to DB, just a helper property
    [JsonIgnore]
    public bool IsOverdue 
    {
        get 
        {
            var phtZone = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
            var nowPht = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, phtZone);
            var dueDatePht = TimeZoneInfo.ConvertTimeFromUtc(DueDate, phtZone);
            
            return Status != (int)ItemStatus.Completed && dueDatePht < nowPht;
        }
    }}