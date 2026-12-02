using DeadlineRadar.Components;
using DeadlineRadar.Services;
using Supabase.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ─── Razor Components ──────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Supabase Client
var supabaseUrl = builder.Configuration["Supabase:Url"]!;
var supabaseKey = builder.Configuration["Supabase:Key"]!;

builder.Services.AddSupabase(supabaseUrl, supabaseKey);

builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ReminderService>();
builder.Services.AddScoped<OcrService>();

builder.Services.AddHostedService<ReminderWorker>();

// ─── Blazor UI helpers ─────────────────────────────────────
builder.Services.AddRazorPages(); // for error pages
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(o =>
    {
        if (builder.Environment.IsDevelopment())
            o.DetailedErrors = true;
    });

var app = builder.Build();

// ─── Pipeline ──────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();