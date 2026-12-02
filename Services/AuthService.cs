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
            _session.SetUser(created.Id, created.Email, created.FullName);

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

        // Optional: Log to the server console to debug
        Console.WriteLine($"Attempting login for: {email}");

        var response = await _supabase.From<User>()
            .Where(u => u.Email == email)
            .Get();

        var user = response.Models.FirstOrDefault();
        
        if (user is null)
        {
            Console.WriteLine("User not found in database.");
            return (false, "Invalid email or password.");
        }

        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            Console.WriteLine("User found but password_hash is null or empty.");
            return (false, "Invalid email or password.");
        }

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        
        if (!isPasswordValid)
        {
            Console.WriteLine("Password verification failed.");
            return (false, "Invalid email or password.");
        }

        _session.SetUser(user.Id, user.Email, user.FullName);
        Console.WriteLine($"Login successful for User ID: {user.Id}");
        return (true, null);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Login exception: {ex.Message}");
        return (false, ex.Message);
    }
}
    public Task LogoutAsync()
    {
        _session.Clear();
        return Task.CompletedTask;
    }
}