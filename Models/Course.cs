using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DeadlineRadar.Models;

[Table("courses")]
public class Course : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("course_code")]
    public string CourseCode { get; set; } = string.Empty;

    [Column("course_name")]
    public string CourseName { get; set; } = string.Empty;

    [Column("instructor")]
    public string? Instructor { get; set; }

    [Column("room")]
    public string? Room { get; set; }

    [Column("schedule_json")]
    public string? ScheduleJson { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}