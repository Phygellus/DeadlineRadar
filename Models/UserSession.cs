namespace DeadlineRadar.Services;

public class UserSession
{
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public bool IsAuthenticated => UserId.HasValue && UserId.Value > 0;

    public void Clear()
    {
        UserId = null;
        Email = null;
        FullName = null;
    }
}