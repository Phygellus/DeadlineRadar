using DeadlineRadar.Models;
using DeadlineRadar.Models.Enums;
using Supabase.Postgrest;

namespace DeadlineRadar.Services;

public class ReminderService
{
    private readonly Supabase.Client _supabase;
    private readonly ILogger<ReminderService> _log;
    private readonly int[] _offsets;

    public ReminderService(
        Supabase.Client supabase,
        ILogger<ReminderService> log,
        IConfiguration config)
    {
        _supabase = supabase;
        _log = log;
        _offsets = config.GetSection("Reminders:OffsetsHours").Get<int[]>()
                   ?? new[] { 48, 24, 2 };
    }

    public async Task DispatchDueAsync()
    {
        var now = DateTime.UtcNow;

        // 1. Fetch pending reminders due now
        var pendingResp = await _supabase.From<ReminderLog>()
            .Where(r => r.Status == (int)ReminderStatus.Pending)
            .Where(r => r.ScheduledFor <= now)
            .Order(r => r.ScheduledFor, Constants.Ordering.Ascending)
            .Limit(50)
            .Get();

        foreach (var reminder in pendingResp.Models)
        {
            try
            {
                // 2. Fetch the related deadline manually (Supabase client has no JOIN auto-include)
                var itemResp = await _supabase.From<DeadlineItem>()
                    .Where(d => d.Id == reminder.DeadlineItemId)
                    .Single();

                if (itemResp is not null)
                {
                    _log.LogInformation(
                        "Reminder: [{Type}] '{Title}' due {Due:u} ({Offset}h before)",
                        (ItemType)itemResp.Type,
                        itemResp.Title,
                        itemResp.DueDate,
                        reminder.OffsetHours);
                }

                reminder.Status = (int)ReminderStatus.Sent;
                reminder.SentAt = now;
                await _supabase.From<ReminderLog>().Update(reminder);
            }
            catch (Exception ex)
            {
                reminder.Status = (int)ReminderStatus.Failed;
                reminder.ErrorMessage = ex.Message.Length > 500
                    ? ex.Message[..500]
                    : ex.Message;
                await _supabase.From<ReminderLog>().Update(reminder);
            }
        }
    }
}