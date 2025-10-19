
namespace URLHealthMonitor.Domain.Exceptions;

public class InvalidUrlException : Exception
{
    public InvalidUrlException() : base("You entered a invalid url")
    {
    }

    public InvalidUrlException(string message, Exception innerException) : base(message, innerException)
    {
    }
}