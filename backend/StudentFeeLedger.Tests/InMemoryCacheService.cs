using backend_asp_template.Interfaces.Service;

namespace StudentFeeLedger.Tests;

internal sealed class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, object> _store = new();
    public int GetCount { get; private set; }
    public int SetCount { get; private set; }
    public List<string> RemovedKeys { get; } = new();

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        GetCount++;
        if (_store.TryGetValue(key, out var val) && val is T typed)
        {
            return Task.FromResult<T?>(typed);
        }

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        SetCount++;
        if (value is not null)
        {
            _store[key] = value;
        }
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        RemovedKeys.Add(key);
        _store.Remove(key);
        return Task.CompletedTask;
    }
}
