using JobScheduler.Services;

namespace JobScheduler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var queue = new JobQueue();
            var scheduler = new Scheduler(queue);

            var monitoring = new MonitoringService();
            var logger = new LoggerService();
            var statistics = new StatisticsService();

            scheduler.JobStateChanged += monitoring.Handle;
            scheduler.JobStateChanged += logger.Handle;
            scheduler.JobStateChanged += statistics.Handle;

            queue.Enqueue(new Job(1, "fast-report", Executors.FastExecuter));
            queue.Enqueue(new Job(2, "fail-fast-import", Executors.FastExecuter));

            queue.Enqueue(new Job(3, "safe-backup", Executors.SafeExecuter));
            queue.Enqueue(new Job(4, "fail-safe-sync", Executors.SafeExecuter));

            queue.Enqueue(new Job(5, "retry-failures-before-success-", Executors.RetryExecuter));
            queue.Enqueue(new Job(6, "retry-failures-before-success-2", Executors.RetryExecuter));
            queue.Enqueue(new Job(7, "fail-retry-task", Executors.RetryExecuter));

            Console.WriteLine("Starting job scheduler...");
            Console.WriteLine();

            scheduler.ExecuteAll();

            Console.WriteLine();
            statistics.ShowStatistics();

            Console.WriteLine("=== ALL JOBS FINISHED ===");
        }
    }
}
