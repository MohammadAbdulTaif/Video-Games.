namespace VideoGamesAPI.Exceptions;

public class VideoGameNotFoundException : Exception
{
    public VideoGameNotFoundException(int id) 
        : base($"Video game with ID {id} was not found")
    {
    }
}

public class UserNotFoundException : Exception
{
    public UserNotFoundException(string identifier) 
        : base($"User with identifier '{identifier}' was not found")
    {
    }
}

public class DuplicateUserException : Exception
{
    public DuplicateUserException(string message) 
        : base(message)
    {
    }
}

public class ValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(Dictionary<string, string[]> errors) 
        : base("One or more validation errors occurred")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string errorMessage) 
        : base($"Validation error for {propertyName}: {errorMessage}")
    {
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] { errorMessage } }
        };
    }
}
