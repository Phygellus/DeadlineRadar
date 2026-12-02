using DeadlineRadar.Models;
using DeadlineRadar.Services;
using Supabase.Postgrest;

namespace DeadlineRadar.Services;

public class AuthService
{
    private readonly Supabase.Client _supabase;
    private readonly UserSession _session;

    public AuthService(Supabase.Client supabase, UserSession session)
    {
        _supabase = supabase;
        _session = session;
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(
        string fullName, string email, string password, string? school = null, string? program = null)
    {
        try
        {
            email = email.Trim().ToLowerInvariant();

            // 1. Check if email already exists
            var existing = await _supabase.From<User>()
                .Where(u => u.Email == email)
                .Get();

            if (existing.Models.Count > 0)
                return (false, "An account with that email already exists.");

            // 2. Hash the password
            var hash = BCrypt.Net.BCrypt.HashPassword(password);

            // 3. Insert new user
            var newUser = new User
            {
                FullName = fullName.Trim(),
                Email = email,
                PasswordHash = hash,
                School = school,
                Program = program,
                CreatedAt = DateTime.UtcNow
            };

            var inserted = await _supabase.From<User>().Insert(newUser);
            var created = inserted.Models.FirstOrDefault();

            if (created is null)
                return (false, "Registration failed. Please try again.");

            // 4. Log them in immediately (no email confirmation)
            _session.UserId = created.Id;
            _session.Email = created.Email;
            _session.FullName = created.FullName;

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
    {
        try
        {
            email = email.Trim().ToLowerInvariant();

            var response = await _supabase.From<User>()
                .Where(u => u.Email == email)
                .Get();

            var user = response.Models.FirstOrDefault();
            if (user is null || string.IsNullOrEmpty(user.PasswordHash))
                return (false, "Invalid email or password.");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, "Invalid email or password.");

            _session.UserId = user.Id;
            _session.Email = user.Email;
            _session.FullName = user.FullName;

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public Task LogoutAsync()
    {
        _session.Clear();
        return Task.CompletedTask;
    }
}