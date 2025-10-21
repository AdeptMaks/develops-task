using ETL.Domain.Models.DTOs;

namespace ETL.Domain.Interfaces.Services;

public interface IDataValidator
{
    (bool isValid, Trip? trip) ValidateCsvRecord(CsvRecord record);
}