using DeadlineRadar.Services;

namespace DeadlineRadar.Services;

public class ReminderWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderWorker> _log;

    public ReminderWorker(IServiceScopeFactory scopeFactory, ILogger<ReminderWorker> log)
    {
        _scopeFactory = scopeFactory;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<ReminderService>();
                await service.DispatchDueAsync();
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Reminder worker cycle failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}