namespace URLHealthMonitor.Domain.ValueObjects;

public class RetryCount
{
    public int Value { get; private set; }

    // Parameterless constructor for EF Core
    public RetryCount()
    {
        Value = 0;
    }

    public RetryCount(int value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
        Value = value;
    }

    public RetryCount Increment() => new RetryCount(Value + 1);
}