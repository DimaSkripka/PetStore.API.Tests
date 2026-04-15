using NUnit.Framework;

namespace TestFramework.PetStore.Commons
{
    public static class PollingHelper
    {
        public static async Task WaitUntilAsync(
            Func<Task<bool>> condition,
            int maxAttempts = 5,
            int delayMs = 500,
            string timeoutMessage = "Condition was not met within the expected time",
            string? apiPerformanceWarning = null)
        {
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                if (await condition())
                {
                    if (attempt > 1)
                    {
                        var warning = apiPerformanceWarning ??
                            $"Resource became available only after {attempt} attempts " +
                            $"({attempt * delayMs}ms total wait time).";

                        TestContext.Progress.WriteLine(
                            $"[PERFORMANCE WARNING] {warning} " +
                            $"Attempts required: {attempt}/{maxAttempts}. " +
                            $"This may indicate API consistency issues under load.");

                        TestContext.Out.WriteLine(
                            $"[PERFORMANCE WARNING] {warning}");
                    }
                    return;
                }

                if (attempt < maxAttempts)
                {
                    TestContext.Progress.WriteLine(
                        $"[POLLING] Attempt {attempt}/{maxAttempts} failed, " +
                        $"retrying in {delayMs}ms...");

                    await Task.Delay(delayMs);
                }
            }

            throw new TimeoutException(
                $"{timeoutMessage}. " +
                $"Checked {maxAttempts} times with {delayMs}ms interval " +
                $"({maxAttempts * delayMs}ms total). " +
                $"API may have consistency or performance issues.");
        }
    }
}