namespace FoodieDatePlanner.Domain.Exceptions;

/// <summary>
/// Exception khi không tìm thấy entity
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key) 
        : base($"Entity '{entityName}' với key ({key}) không tìm thấy.")
    {
    }
}
