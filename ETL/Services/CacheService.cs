using System.Text.Json;
using StackExchange.Redis;

namespace ETL.Services;

public class CacheService(IConnectionMultiplexer redis)
{
    private readonly IDatabase _database = redis.GetDatabase();
    public async Task SetValueAsync<T>(string key, T value)
    {
        var serializedValue = JsonSerializer.Serialize(value);
        await _database.StringSetAsync(key, serializedValue);
    }

    public async Task<T?> GetValueAsync<T>(string key)
    {
        var serializedValue = await _database.StringGetAsync(key);

        if (serializedValue.IsNullOrEmpty)
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(serializedValue!);
    }
}