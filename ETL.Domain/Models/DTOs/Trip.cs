namespace ETL.Domain.Models.DTOs;

public class Trip
{
    public DateTime PickupDateTime { get; set; }
    public DateTime DropoffDateTime { get; set; }
    public int PassengerCount { get; set; }
    public double TripDistance { get; set; }
    public string StoreAndFwdFlag { get; set; }
    public int PULocationID { get; set; }
    public int DOLocationID { get; set; }
    public decimal FareAmount { get; set; }
    public decimal TipAmount { get; set; }
    
    public override bool Equals(object? obj)
    {
        if (obj is not Trip other)
            return false;

        return PickupDateTime.Equals(other.PickupDateTime) &&
               DropoffDateTime.Equals(other.DropoffDateTime) &&
               PassengerCount.Equals(other.PassengerCount);
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(
            PickupDateTime,
            DropoffDateTime,
            PassengerCount
        );
    }
}