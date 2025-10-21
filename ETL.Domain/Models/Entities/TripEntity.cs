using System.ComponentModel.DataAnnotations.Schema;

namespace ETL.Domain.Models.Entities;

public class TripEntity
{
    public int Id { get; set; }
    [Column("tpep_pickup_datetime")]
    public DateTime PickupDateTime { get; set; }
    [Column("tpep_dropoff_datetime")]
    public DateTime DropoffDateTime { get; set; }
    [Column("passenger_count")]
    public int PassengerCount { get; set; }
    [Column("trip_distance")]
    public double TripDistance { get; set; }
    [Column("store_and_fwd_flag")]
    public string StoreAndFwdFlag { get; set; }
    [Column("PULocationID")]
    public int PULocationID { get; set; }
    [Column("DOLocationID")]
    public int DOLocationID { get; set; }
    [Column("fare_amount")]
    public decimal FareAmount { get; set; }
    [Column("tip_amount")]
    public decimal TipAmount { get; set; }
}