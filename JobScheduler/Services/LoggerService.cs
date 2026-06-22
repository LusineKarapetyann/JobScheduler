public class LoggerService
{
    public void Handle(object? sender, JobEventArgs e)
    {
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        if (e.Error != null)
        {
            Console.WriteLine(
                $"[{time}] {e.EventName} - JobId={e.Job.Id}, " +
                $"Error={e.Error.Message}"
            );
        }
        else
        {
            Console.WriteLine(
                $"[{time}] {e.EventName} - JobId={e.Job.Id}, Status={e.Job.Status}"
            );
        }
    }
}