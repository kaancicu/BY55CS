namespace StudentTaskTracker.Exceptions;

public class InvalidTaskDataException : Exception
{
    public InvalidTaskDataException(string message) : base(message)
    {
    }
}
