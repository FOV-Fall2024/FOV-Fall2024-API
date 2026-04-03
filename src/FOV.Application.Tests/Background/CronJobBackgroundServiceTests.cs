using FOV.Presentation.Infrastructure.BackgroundServer;

namespace FOV.Application.Tests.Background;

public class CronJobBackgroundServiceTests
{
    [Fact]
    public async Task ExecuteAsync_RunsScheduledWork()
    {
        var worker = new TestCronJobBackgroundService();
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));

        await worker.StartAsync(cts.Token);
        await Task.Delay(150, CancellationToken.None);
        await worker.StopAsync(CancellationToken.None);

        Assert.True(worker.InvocationCount > 0);
    }

    private sealed class TestCronJobBackgroundService : CronJobBackgroundService
    {
        public int InvocationCount { get; private set; }

        public TestCronJobBackgroundService()
        {
            Cron = "0/1 * * * * ?";
        }

        protected override Task DoWork(CancellationToken stoppingToken)
        {
            InvocationCount++;
            return Task.CompletedTask;
        }
    }
}
