using System.Text.Json;
using Bds.BuildingBlocks.Application.Abstractions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Bds.BuildingBlocks.Infrastructure.Caching;

public sealed class DistributedCacheService(IDistributedCache cache, ILogger<DistributedCacheService> logger) : ICacheService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<T> GetOrCreateAsync<T>(string key, TimeSpan expiration, Func<CancellationToken, Task<T>> factory, CancellationToken ct)
    {
        try
        {
            var cached = await cache.GetAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<T>(cached, Json)!;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // A cache outage must not fail the request; the database stays the source of truth.
            logger.LogWarning(ex, "Cache read failed for {CacheKey}", key);
        }

        var value = await factory(ct);
        try
        {
            await cache.SetAsync(key, JsonSerializer.SerializeToUtf8Bytes(value, Json),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = expiration }, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Cache write failed for {CacheKey}", key);
        }
        return value;
    }
}
