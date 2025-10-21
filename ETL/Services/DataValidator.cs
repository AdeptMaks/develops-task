using System.Runtime.Intrinsics.X86;
using ETL.Domain.Interfaces.Services;
using ETL.Domain.Models.DTOs;

namespace ETL.Services;

public class DataValidator : IDataValidator
{
    public (bool isValid, Trip? trip) ValidateCsvRecord(CsvRecord record)
    {
        (bool isValid, Trip? trip) baseResponse = (false, null);
        if (!DateTime.TryParse(record.PickupDateTime, out var pickupDateTime))
            return baseResponse;

        if (!DateTime.TryParse(record.DropoffDateTime, out var dropoffDateTime))
            return baseResponse;

        if (!int.TryParse(record.PassengerCount, out var passengerCount))
            return baseResponse;

        if (!double.TryParse(record.TripDistance, out var tripDistance))
            return baseResponse;

        if (string.IsNullOrWhiteSpace(record.StoreAndFwdFlag))
            return baseResponse;

        if (record.StoreAndFwdFlag.Trim() != "Y" && record.StoreAndFwdFlag.Trim() != "N")
            return baseResponse;

        if (!int.TryParse(record.PULocationID.Trim(), out var puLocationID))
            return baseResponse;

        if (!int.TryParse(record.DOLocationID.Trim(), out var doLocationID))
            return baseResponse;
        if (!decimal.TryParse(record.FareAmount.Trim(), out var fareAmount))
            return baseResponse;
        if (!decimal.TryParse(record.TipAmount.Trim(), out var tipAmount))
            return baseResponse;

        var trip = new Trip
        {
            PickupDateTime = pickupDateTime,
            DropoffDateTime = dropoffDateTime,
            PassengerCount = passengerCount,
            TripDistance = tripDistance,
            StoreAndFwdFlag = record.StoreAndFwdFlag.Trim(),
            PULocationID = puLocationID,
            DOLocationID = doLocationID,
            FareAmount = fareAmount,
            TipAmount = tipAmount
        };
        return (true, trip);
    }
}