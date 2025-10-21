using ETL.Domain.Interfaces.Repositories;
using ETL.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETL.Data.Repositories;

public class TripRepository(AppDbContext context) : ITripRepository
{
    public async Task Add(TripEntity trip, CancellationToken token = default)
    {
        await context.Trips.AddAsync(trip, token);
        await context.SaveChangesAsync(token);
    }
    public async Task<List<TripEntity>> GetAll(CancellationToken token = default)
    {
        return await context.Trips
            .AsNoTracking()
            .ToListAsync(cancellationToken: token);
    }
    public async Task Delete(int id, CancellationToken token = default)
    {
        await context.Trips
            .Where(t => t.Id == id)
            .ExecuteDeleteAsync(cancellationToken: token);
    }
    public async Task Update(TripEntity trip, CancellationToken token = default)
    {
        await context.Trips
            .Where(t => t.Id == trip.Id)
            .ExecuteUpdateAsync(t => t
                .SetProperty(p => p.PickupDateTime, trip.PickupDateTime)
                .SetProperty(p => p.DropoffDateTime, trip.DropoffDateTime)
                .SetProperty(p => p.PassengerCount, trip.PassengerCount)
                .SetProperty(p => p.TripDistance, trip.TripDistance)
                .SetProperty(p => p.StoreAndFwdFlag, trip.StoreAndFwdFlag)
                .SetProperty(p => p.PULocationID, trip.PULocationID)
                .SetProperty(p => p.DOLocationID, trip.DOLocationID)
                .SetProperty(p => p.FareAmount, trip.FareAmount)
                .SetProperty(p => p.TipAmount, trip.TipAmount)
, cancellationToken: token);
    }
    public async Task<TripEntity?> GetById(int id, CancellationToken token = default)
    {
        return await context.Trips
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken: token);
    }
    public async Task AddMany(List<TripEntity> trips, CancellationToken token = default)
    {
        await context.Trips.AddRangeAsync(trips, token);
        await context.SaveChangesAsync(token);
    }

}