namespace ConsoleApp.Exceptions;

public class LibraryValidationException : Exception
{
    public LibraryValidationException(string message)
        : base(message)
    {
    }
}
