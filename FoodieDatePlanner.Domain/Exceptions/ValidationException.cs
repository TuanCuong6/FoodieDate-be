namespace FoodieDatePlanner.Domain.Exceptions;

/// <summary>
/// Exception cho validation errors
/// </summary>
public class ValidationException : DomainException
{
    public ValidationException(string message) : base(message)
    {
    }
    
    public Dictionary<string, string[]> Errors { get; set; } = new();
}
