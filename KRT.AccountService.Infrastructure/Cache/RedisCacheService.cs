using KRT.AccountService.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KRT.AccountService.Infrastructure.Cache;

/// <summary>
/// Implementation of ICacheService using Redis.
/// Provides distributed caching with TTL support and proper error handling.
/// </summary>
public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisCacheService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        WriteIndented = false
    };

    public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a value from cache.
    /// </summary>
    /// <typeparam name="T">Type of value to retrieve.</typeparam>
    /// <param name="key">Cache key.</param>
    /// <returns>Cached value if exists; null otherwise.</returns>
    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            _logger.LogDebug("Attempting cache GET for key: {CacheKey}", key);

            var value = await _cache.GetStringAsync(key);

            if (value is null)
            {
                _logger.LogDebug("Cache MISS for key: {CacheKey}", key);
                return default;
            }

            var deserialized = JsonSerializer.Deserialize<T>(value, JsonOptions);

            _logger.LogDebug("Cache HIT for key: {CacheKey}", key);

            return deserialized;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Error deserializing cached value for key: {CacheKey}", key);
            // Remove corrupted cache entry
            await RemoveAsync(key);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving from cache for key: {CacheKey}", key);
            return default;
        }
    }

    /// <summary>
    /// Sets a value in cache with expiration.
    /// </summary>
    /// <typeparam name="T">Type of value to cache.</typeparam>
    /// <param name="key">Cache key.</param>
    /// <param name="value">Value to cache.</param>
    /// <param name="ttl">Time to live for the cached value.</param>
    public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
    {
        try
        {
            _logger.LogDebug(
                "Setting cache for key: {CacheKey}, TTL: {CacheTtlSeconds}s",
                key,
                ttl.TotalSeconds);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl,
                SlidingExpiration = null // Use absolute expiration for predictable behavior
            };

            var json = JsonSerializer.Serialize(value, JsonOptions);
            await _cache.SetStringAsync(key, json, options);

            _logger.LogDebug("Cache SET successful for key: {CacheKey}", key);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error serializing value for cache key: {CacheKey}", key);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error setting cache for key: {CacheKey}", key);
            throw;
        }
    }

    /// <summary>
    /// Removes a value from cache.
    /// </summary>
    /// <param name="key">Cache key.</param>
    public async Task RemoveAsync(string key)
    {
        try
        {
            _logger.LogDebug("Removing cache entry for key: {CacheKey}", key);

            await _cache.RemoveAsync(key);

            _logger.LogDebug("Cache REMOVE successful for key: {CacheKey}", key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache entry for key: {CacheKey}", key);
            // Don't throw - cache removal shouldn't fail the operation
        }
    }
}
