using System.Collections;
using System.Data;

public class JobQueue : IEnumerable
{
    private Job[] jobs;
    private int count;
    public int Count => count;

    public JobQueue(int capacity = 4)
    {
        jobs = new Job[capacity > 0 ? capacity : 4];
        count = 0;
    }
    public void Enqueue(Job job)
    {
        if (job == null)
            throw new ArgumentNullException(nameof(job));

        if (count == jobs.Length)
            Resize();

        jobs[count++] = job;
    }
    public void Resize()
    {
        Job[] newArray = new Job[jobs.Length * 2];
        Array.Copy(jobs, newArray, count);
        jobs = newArray;
    }
    public IEnumerator GetEnumerator()
    {
        Job[] snapshot = new Job[count];
        Array.Copy(jobs, snapshot, count);

        return new JobQueueEnumerator(snapshot, count);
    }
}

public class JobQueueEnumerator : IEnumerator
{
    private readonly Job[] _jobs;
    private readonly int _count;
    private int _position;

    public JobQueueEnumerator(Job[] jobs, int count)
    {
        _jobs = jobs;
        _count = count;
        _position = -1;
    }

    public object Current
    {
        get
        {
            if (_position < 0 || _position >= _count)
                throw new InvalidOperationException("Enumerator is positioned before the first element or after the last element.");

            return _jobs[_position];
        }
    }

    public bool MoveNext()
    {
        while (++_position < _count)
        {
            if (_jobs[_position].Status == JobStatus.Pending)
                return true;
        }

        return false;
    }

    public void Reset()
    {
        _position = -1;
    }
}