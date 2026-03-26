namespace Api.Exceptions;

public class RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("Um ou mais campos estao invalidos.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

