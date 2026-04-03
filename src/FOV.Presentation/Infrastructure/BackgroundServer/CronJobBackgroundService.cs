using Quartz;

namespace FOV.Presentation.Infrastructure.BackgroundServer;

public abstract class CronJobBackgroundService : BackgroundService
{
    protected string Cron { get; set; } = string.Empty;
    protected virtual TimeProvider TimeProvider => TimeProvider.System;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(Cron))
        {
            throw new InvalidOperationException("Cron expression is required.");
        }

        var cron = new CronExpression(Cron);

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = TimeProvider.GetUtcNow();
            var next = cron.GetNextValidTimeAfter(now);

            if (next is null)
            {
                break;
            }

            var delay = next.Value - now;
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }

            if (!stoppingToken.IsCancellationRequested)
            {
                await DoWork(stoppingToken);
            }
        }
    }

    protected abstract Task DoWork(CancellationToken stoppingToken);
}
