using ETL.Domain.Models.Entities;

namespace ETL.Domain.Interfaces.Repositories;

public interface ITripRepository
{
    Task Add(TripEntity trip, CancellationToken token = default);
    Task<List<TripEntity>> GetAll(CancellationToken token = default);
    Task Delete(int id, CancellationToken token = default);
    Task Update(TripEntity trip, CancellationToken token = default);
    Task<TripEntity?> GetById(int id, CancellationToken token = default);
    Task AddMany(List<TripEntity> trips, CancellationToken token = default);
}