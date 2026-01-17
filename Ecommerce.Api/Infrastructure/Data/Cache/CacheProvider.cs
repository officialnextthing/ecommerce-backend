using StackExchange.Redis;

namespace Ecommerce.Api.Infrastructure.Data.Cache;

/// <summary>
/// Interface for cache operations
/// </summary>
public interface ICacheProvider
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value, TimeSpan? expiry = null);
    Task<bool> DeleteAsync(string key);
    Task<bool> ExistsAsync(string key);
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
}

/// <summary>
/// Redis cache provider implementation
/// </summary>
public class RedisCacheProvider : ICacheProvider, IDisposable
{
    private readonly ConnectionMultiplexer _redis;
    private readonly IDatabase _database;

    public RedisCacheProvider(string connectionString)
    {
        _redis = ConnectionMultiplexer.Connect(connectionString);
        _database = _redis.GetDatabase();
    }

    public async Task<string?> GetAsync(string key)
    {
        RedisValue value = await _database.StringGetAsync(key);
        return value.HasValue ? value.ToString() : null;
    }

    public async Task SetAsync(string key, string value, TimeSpan? expiry = null)
    {
        await _database.StringSetAsync(key, value, expiry);
    }

    public async Task<bool> DeleteAsync(string key)
    {
        return await _database.KeyDeleteAsync(key);
    }

    public async Task<bool> ExistsAsync(string key)
    {
        return await _database.KeyExistsAsync(key);
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        string? value = await GetAsync(key);
        if (value == null)
            return default;
        
        return System.Text.Json.JsonSerializer.Deserialize<T>(value);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        string serialized = System.Text.Json.JsonSerializer.Serialize(value);
        await SetAsync(key, serialized, expiry);
    }

    public void Dispose()
    {
        _redis.Dispose();
    }
}
