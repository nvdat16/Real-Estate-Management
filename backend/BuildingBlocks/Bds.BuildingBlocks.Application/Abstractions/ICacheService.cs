namespace Bds.BuildingBlocks.Application.Abstractions;

public interface ICacheService
{
    Task<T> GetOrCreateAsync<T>(string key, TimeSpan expiration, Func<CancellationToken, Task<T>> factory, CancellationToken ct);
}
