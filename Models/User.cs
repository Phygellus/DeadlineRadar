using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace DeadlineRadar.Models;

[Table("users")]
public class User : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("password_hash")]
    public string? PasswordHash { get; set; }

    [Column("school")]
    public string? School { get; set; }

    [Column("program")]
    public string? Program { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}