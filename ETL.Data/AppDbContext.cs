
using ETL.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETL.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TripEntity> Trips { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TripEntity>()
            .Property(t => t.Id)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<TripEntity>()
            .Property(t => t.StoreAndFwdFlag).HasMaxLength(3);

        modelBuilder.Entity<TripEntity>(entity =>
       {
           entity.Property(t => t.FareAmount)
                 .HasPrecision(18, 4);

           entity.Property(t => t.TipAmount)
                 .HasPrecision(18, 4);
       });
        modelBuilder.Entity<TripEntity>(entity =>
        {
            entity.HasIndex(t => t.PULocationID)
                     .IncludeProperties(t => t.TipAmount)
                     .HasDatabaseName("IX_PULocation_Tip");

            entity.HasIndex(t => t.TripDistance)
                  .HasDatabaseName("IX_TripDistance");

            entity.HasIndex(t => new { t.PickupDateTime, t.DropoffDateTime })
                  .HasDatabaseName("IX_TripDuration");
        });
    }
}
