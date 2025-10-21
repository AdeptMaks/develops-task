using ETL.Domain.Models.Entities;
using CsvHelper;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ETL.Domain.Interfaces.Services;

namespace ETL.Services;

public class DuplicateFileService(ILogger<DuplicateFileService> logger) : IDuplicateFileService
{
    public async Task HandleDuplicates<T>(List<T> duplicates, CancellationToken cancellationToken)
    {
        if (duplicates.Count == 0)
        {
            logger.LogInformation("No duplicates found to write.");
            return;
        }

        var filePath = "../duplicates.csv";

        try
        {
            await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await using var writer = new StreamWriter(stream);

            await using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);
            await csvWriter.WriteRecordsAsync(duplicates, cancellationToken);

            logger.LogInformation("Successfully wrote duplicates to {File}", filePath);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to write duplicates to CSV file.");
            throw;
        }
    }
}
