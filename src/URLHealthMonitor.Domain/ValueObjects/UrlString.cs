namespace URLHealthMonitor.Domain.ValueObjects;

public class UrlString
{
    public string Value { get; private set; }

    // Parameterless constructor for EF Core
    public UrlString()
    {
        Value = string.Empty;
    }

    public UrlString(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL cannot be empty.", nameof(url));
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
        {
            throw new ArgumentException("Invalid URL format.", nameof(url));
        }

        Value = url;
    }

    public override string ToString() => Value;
}