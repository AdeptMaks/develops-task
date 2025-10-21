using System.Globalization;
using AutoMapper;
using CsvHelper;
using ETL.Domain.Interfaces.Repositories;
using ETL.Domain.Interfaces.Services;
using ETL.Domain.Models.DTOs;
using ETL.Domain.Models.Entities;
using ETL.Domain.Models.Utils;
using Microsoft.Extensions.Logging;

namespace ETL.Services;

public class UrlService(
    HttpClient httpClient,
    ITripRepository tripRepository,
    DuplicateFileService duplicateFileService,
    DataValidator dataValidator,
    IMapper mapper,
    ILogger<UrlService> logger) : IUrlService
{
    public async Task<Response<List<CsvRecord>>> ExtractRecords(string url, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Processing URL: {Url}", url);
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var uniqueValues = new List<CsvRecord>();
            await foreach (var record in csv.GetRecordsAsync<CsvRecord>(cancellationToken))
            {
                uniqueValues.Add(record);
            }
            return new(uniqueValues);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing URL: {Url}", url);
            return new("Invalid url");
        }
    }

    public async Task<(List<Trip> trips, List<Trip> duplicates)> TransformRecords(List<CsvRecord> records, CancellationToken cancellationToken)
    {
        var trips = new HashSet<Trip>();
        var duplicates = new List<Trip>();
        foreach (var record in records)
        {
            var (isValid, trip) = dataValidator.ValidateCsvRecord(record);
            if (!isValid)
            {
                logger.LogWarning("Invalid record found and skipped");
                continue;
            }

            if (trip!.StoreAndFwdFlag == "Y")
            {
                trip.StoreAndFwdFlag = "Yes";
            }
            else
            {
                trip.StoreAndFwdFlag = "No";
            }

            if (!trips.Add(trip!))
            {
                duplicates.Add(trip!);
            }
        }
        return ([.. trips], duplicates);
    }

    public async Task SaveRecords(List<Trip> records, CancellationToken cancellationToken)
    {
        var tripEntities = records.Select(t => mapper.Map<TripEntity>(t));
        await tripRepository.AddMany([.. tripEntities], cancellationToken);
    }

    public async Task<bool> HandleDuplicates(List<Trip> duplicates, CancellationToken cancellationToken)
    {
        try
        {
            await duplicateFileService.HandleDuplicates(duplicates, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error handling duplicates");
            return false;
        }
    }
}