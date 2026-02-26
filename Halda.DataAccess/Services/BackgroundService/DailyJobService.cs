using Halda.DataAccess.Repositories.RawQueryHelper;
using Microsoft.Extensions.Hosting;

public class DailyJobService : IHostedService, IDisposable
{
    private readonly IRawQueryHelper _rawQueryHelper;
    private Timer? _timer;

    public DailyJobService(IRawQueryHelper rawQueryHelper)
    {
        _rawQueryHelper = rawQueryHelper;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        ScheduleNextRun();
        return Task.CompletedTask;
    }

    private void ScheduleNextRun()
    {
        var now = DateTime.Now;
        //var runTime = now.AddSeconds(10); Every 10 second

        var runTime = now.Date.AddDays(1).AddHours(0).AddMinutes(30); // 12:00 AM next day

        var timeUntilRun = runTime - now;
        if (timeUntilRun < TimeSpan.Zero)
            timeUntilRun = TimeSpan.Zero;

        _timer = new Timer(async _ =>
        {
            await RunJob();
            ScheduleNextRun(); // Reschedule for next day
        },
        null,
        timeUntilRun,
        Timeout.InfiniteTimeSpan);
    }

    private async Task RunJob()
    {
        try
        {
            var sql = "CALL public.prc_leavebalancaupdate('29c831ea-9d4c-4d76-8996-c480f34e3113',NULL,  CURRENT_DATE,CURRENT_DATE);";
            await _rawQueryHelper.ExecuteAsync(sql);
            Console.WriteLine($"[DailyJobService] Running job at {DateTime.Now}");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DailyJobService] Error: {ex.Message}");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
