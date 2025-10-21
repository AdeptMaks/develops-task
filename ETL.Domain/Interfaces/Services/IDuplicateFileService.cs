namespace ETL.Domain.Interfaces.Services;

public interface IDuplicateFileService
{
    Task HandleDuplicates<T>(List<T> duplicates, CancellationToken cancellationToken);
}
