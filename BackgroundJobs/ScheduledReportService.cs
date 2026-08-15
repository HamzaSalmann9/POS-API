using POS.Api.Repositories;
using POS.Api.Services;

namespace POS.Api.BackgroundJobs;

// Polls every 30 minutes: if it's the configured send hour and the daily/weekly/
// monthly report hasn't gone out yet for the current period, sends it. Deliberately
// a plain timer loop rather than Hangfire/Quartz — this app runs on one PC with one
// process, so a scheduling library would be added complexity with no real benefit.
public class ScheduledReportService : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ScheduledReportService> _logger;

    public ScheduledReportService(IServiceScopeFactory scopeFactory, ILogger<ScheduledReportService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Small delay so this doesn't compete with app startup.
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Scheduled report check failed.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var settingsRepo = scope.ServiceProvider.GetRequiredService<ISettingsRepository>();
        var emailService = scope.ServiceProvider.GetRequiredService<IReportEmailService>();

        var settings = (await settingsRepo.GetAllAsync()).ToDictionary(s => s.Key, s => s.Value);
        var sendHour = int.TryParse(settings.GetValueOrDefault("ReportSendHour"), out var h) ? h : 20;
        var now = DateTime.Now;

        if (now.Hour != sendHour) return;

        var today = now.Date;

        if (IsEnabled(settings, "ReportDailyEnabled") && LastSent(settings, "LastDailyReportSentDate") != today)
        {
            var start = today.AddDays(-1);
            await emailService.SendReportEmailAsync(start, today, "Daily");
            await settingsRepo.SetAsync("LastDailyReportSentDate", today.ToString("yyyy-MM-dd"));
        }

        if (IsEnabled(settings, "ReportWeeklyEnabled") && now.DayOfWeek == DayOfWeek.Monday
            && LastSent(settings, "LastWeeklyReportSentDate") != today)
        {
            var start = today.AddDays(-7);
            await emailService.SendReportEmailAsync(start, today, "Weekly");
            await settingsRepo.SetAsync("LastWeeklyReportSentDate", today.ToString("yyyy-MM-dd"));
        }

        if (IsEnabled(settings, "ReportMonthlyEnabled") && now.Day == 1
            && LastSent(settings, "LastMonthlyReportSentDate") != today)
        {
            var start = today.AddMonths(-1);
            await emailService.SendReportEmailAsync(start, today, "Monthly");
            await settingsRepo.SetAsync("LastMonthlyReportSentDate", today.ToString("yyyy-MM-dd"));
        }
    }

    private static bool IsEnabled(Dictionary<string, string> settings, string key) =>
        bool.TryParse(settings.GetValueOrDefault(key), out var v) && v;

    private static DateTime? LastSent(Dictionary<string, string> settings, string key) =>
        DateTime.TryParse(settings.GetValueOrDefault(key), out var d) ? d.Date : null;
}
