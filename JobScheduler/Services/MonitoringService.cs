public class MonitoringService
{
    public void Handle(object? sender, JobEventArgs e)
    {
        Console.WriteLine(
            $"[MONITOR] Event: {e.EventName}, " +
            $"JobId: {e.Job.Id}, Status: {e.Job.Status}"
        );
    }
}