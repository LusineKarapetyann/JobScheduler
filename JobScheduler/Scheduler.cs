using System;

public class Scheduler
{
    private readonly JobQueue jobQueue;

    public event EventHandler<JobEventArgs>? JobStateChanged;

    public Scheduler(JobQueue queue)
    {
        jobQueue = queue ?? throw new ArgumentNullException(nameof(queue));
    }

    public void ExecuteAll()
    {
        foreach (Job job in jobQueue)
            ExecuteJob(job);
    }

    private void ExecuteJob(Job job)
    {
        job.Status = JobStatus.Running;
        OnJobStateChanged(job, "JobStarted");

        try
        {
            if (job.Executor == null)
                throw new InvalidOperationException($"Job {job.Id} has no executor");

            job.Executor(job);

            job.Status = JobStatus.Completed;
            OnJobStateChanged(job, "JobCompleted");
        }
        catch (Exception ex)
        {
            job.Status = JobStatus.Failed;
            OnJobStateChanged(job, "JobFailed", ex);
        }
        finally
        {
            Console.WriteLine(
                $"[SCHEDULER] Finished: ID={job.Id}, Name={job.Name}, Status={job.Status}"
            );
        }
    }

    private void OnJobStateChanged(Job job, string eventName, Exception? error = null)
    {
        JobStateChanged?.Invoke(
            this,
            new JobEventArgs(job, eventName, error)
        );
    }
}