using System.Threading;
using System.Threading.Tasks;

namespace backend.Interfaces.Service
{
    public sealed record IdempotencyAcquireResult(
        bool Acquired,
        bool IsInProgress,
        int? CachedStatusCode,
        string? CachedBodyJson);

    public interface IIdempotencyService
    {
        Task<IdempotencyAcquireResult> TryAcquireAsync(string operation, string key, CancellationToken cancellationToken = default);
        Task CompleteAsync(string operation, string key, int statusCode, object responseBody, CancellationToken cancellationToken = default);
        Task ReleaseAsync(string operation, string key, CancellationToken cancellationToken = default);
    }
}
