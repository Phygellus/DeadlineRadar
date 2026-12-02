using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DeadlineRadar.Models;

[Table("reminder_logs")]
public class ReminderLog : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("deadline_item_id")]
    public int DeadlineItemId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("scheduled_for")]
    public DateTime ScheduledFor { get; set; }

    [Column("sent_at")]
    public DateTime? SentAt { get; set; }

    [Column("offset_hours")]
    public int OffsetHours { get; set; }

    [Column("channel")]
    public int Channel { get; set; }

    [Column("status")]
    public int Status { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}