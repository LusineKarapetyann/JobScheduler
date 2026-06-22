using System.Text;

public static class Executors
{
    public static void FastExecuter(Job job)
    {
        if (job == null)
            throw new ArgumentNullException(nameof(job));

        if (job.Name?.ToLower().Contains("fail-fast") == true)
            throw new Exception("FastExecutor failed (fail-fast detected)");
    }

    public static void SafeExecuter(Job job)
    {
        try
        {
            if (job.Name?.ToLower().Contains("fail-safe") == true)
                throw new Exception("SafeExecutor failed inside job.");
        }
        catch (Exception ex)
        {
            throw new Exception($"SafeExecutor error for Job {job.Id}", ex);
        }
    }

    public static void RetryExecuter(Job job)
    {
        var failuresBeforeSuccess = RetryFailuresBeforeSuccess(job);

        for (var attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                if (job.Name.IndexOf("fail-retry", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new InvalidOperationException("RetryExecutor immediate failure for job: " + job.Name);

                if (attempt <= failuresBeforeSuccess)
                    throw new InvalidOperationException("RetryExecutor transient failure on attempt " + attempt);

                return;
            }
            catch
            {
                if (attempt == 3)
                    throw;
            }
        }
    }

    private static int RetryFailuresBeforeSuccess(Job job)
    {
        if (string.IsNullOrEmpty(job.Name))
            return 0;

        const string marker = "failures-before-success-";
        var markerIndex = job.Name.IndexOf(marker, StringComparison.OrdinalIgnoreCase);

        if (markerIndex < 0)
            return 0;

        var valueStart = markerIndex + marker.Length;
        var digits = new StringBuilder();

        for (var i = valueStart; i < job.Name.Length; i++)
        {
            if (char.IsDigit(job.Name[i]))
                digits.Append(job.Name[i]);
            else
                break;
        }

        return int.TryParse(digits.ToString(), out int failures) ? failures : 0;
    }
}