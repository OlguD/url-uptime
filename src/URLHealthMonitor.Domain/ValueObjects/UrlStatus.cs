namespace URLHealthMonitor.Domain.ValueObjects;

public class UrlStatus
{
    public int StatusCode { get; private set; }
    public bool IsSuccess => StatusCode >= 200 && StatusCode < 400;

    // Parameterless constructor for EF Core
    public UrlStatus()
    {
        StatusCode = 0;
    }

    public UrlStatus(int statusCode)
    {
        if (statusCode < 100 || statusCode > 599)
            throw new ArgumentOutOfRangeException(nameof(statusCode), "Invalid HTTP status code.");

        StatusCode = statusCode;
    }

    public override string ToString() => StatusCode.ToString();
}