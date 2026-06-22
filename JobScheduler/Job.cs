public delegate void JobExecutor(Job job);

public class Job
{
    public int Id { get; set; }
    public string Name { get; set; }
    public JobStatus Status { get; set; }
    public JobExecutor Executor { get; set; }


    public Job(int id, string name, JobExecutor executor)
    {
        Id = id;
        Name = name;
        Executor = executor;
        Status = JobStatus.Pending;
    }
}
