namespace DeadlineRadar.Services;

public class UserSession
{
    public int? UserId { get; private set; }
    public string? Email { get; private set; }
    public string? FullName { get; private set; }
    
    public bool IsAuthenticated => UserId.HasValue && UserId.Value > 0;

    // Event to notify components when auth state changes
    public event Action? OnChange;

    public void SetUser(int id, string email, string fullName)
    {
        UserId = id;
        Email = email;
        FullName = fullName;
        NotifyStateChanged();
    }

    public void Clear()
    {
        UserId = null;
        Email = null;
        FullName = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}