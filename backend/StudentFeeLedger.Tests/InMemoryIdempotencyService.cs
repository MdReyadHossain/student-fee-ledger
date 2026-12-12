using System.Text.Json;
using backend.Interfaces.Service;

namespace StudentFeeLedger.Tests;

internal sealed class InMemoryIdempotencyService : IIdempotencyService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly Dictionary<string, (bool InProgress, int StatusCode, string? BodyJson)> _store = new();
    public List<string> ReleasedKeys { get; } = new();

    public void SeedInProgress(string operation, string key)
    {
        _store[$"idemp:{operation}:{key}"] = (true, 0, null);
    }

    public Task<IdempotencyAcquireResult> TryAcquireAsync(string operation, string key, CancellationToken cancellationToken = default)
    {
        var fullKey = $"idemp:{operation}:{key}";
        if (_store.TryGetValue(fullKey, out var entry))
        {
            if (entry.InProgress)
            {
                return Task.FromResult(new IdempotencyAcquireResult(false, true, null, null));
            }

            return Task.FromResult(new IdempotencyAcquireResult(false, false, entry.StatusCode, entry.BodyJson));
        }

        _store[fullKey] = (true, 0, null);
        return Task.FromResult(new IdempotencyAcquireResult(true, false, null, null));
    }

    public Task CompleteAsync(string operation, string key, int statusCode, object responseBody, CancellationToken cancellationToken = default)
    {
        var fullKey = $"idemp:{operation}:{key}";
        _store[fullKey] = (false, statusCode, JsonSerializer.Serialize(responseBody, JsonOptions));
        return Task.CompletedTask;
    }

    public Task ReleaseAsync(string operation, string key, CancellationToken cancellationToken = default)
    {
        var fullKey = $"idemp:{operation}:{key}";
        ReleasedKeys.Add(fullKey);
        if (_store.TryGetValue(fullKey, out var entry) && entry.InProgress)
        {
            _store.Remove(fullKey);
        }
        return Task.CompletedTask;
    }
}
