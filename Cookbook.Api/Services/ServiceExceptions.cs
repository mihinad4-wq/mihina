namespace Cookbook.Api.Services;

public class EntityNotFoundException(string message) : Exception(message);
public class ConflictException(string message) : Exception(message);
public class InvalidRecipeException(Dictionary<string, string[]> errors) : Exception("Ошибки валидации.")
{
    public Dictionary<string, string[]> Errors { get; } = errors;
}
