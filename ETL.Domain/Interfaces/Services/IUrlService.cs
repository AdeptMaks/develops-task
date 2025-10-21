using ETL.Domain.Models.DTOs;
using ETL.Domain.Models.Utils;

namespace ETL.Domain.Interfaces.Services;

public interface IUrlService
{
    Task<Response<List<CsvRecord>>> ExtractRecords(string url, CancellationToken cancellationToken);
    Task<(List<Trip> trips, List<Trip> duplicates)> TransformRecords(List<CsvRecord> records, CancellationToken cancellationToken);
    Task SaveRecords(List<Trip> records, CancellationToken cancellationToken);
    Task<bool> HandleDuplicates(List<Trip> duplicates, CancellationToken cancellationToken);



}

