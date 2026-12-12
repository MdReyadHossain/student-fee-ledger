using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Service;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace backend.Services
{
    public class RedisIdempotencyService : IIdempotencyService
    {
        private const string InProgressMarker = "IN_PROGRESS";
        private static readonly TimeSpan InProgressTtl = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan CompletedTtl = TimeSpan.FromHours(24);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IConnectionMultiplexer _redis;
        private readonly ILogger<RedisIdempotencyService> _logger;

        private sealed record StoredIdempotencyRecord(int StatusCode, string BodyJson);

        public RedisIdempotencyService(IConnectionMultiplexer redis, ILogger<RedisIdempotencyService> logger)
        {
            _redis = redis;
            _logger = logger;
        }

        public static string BuildKey(string operation, string key) => $"idemp:{operation}:{key}";

        public async Task<IdempotencyAcquireResult> TryAcquireAsync(string operation, string key, CancellationToken cancellationToken = default)
        {
            var redisKey = BuildKey(operation, key);

            try
            {
                var db = _redis.GetDatabase();
                var acquired = await db.StringSetAsync(redisKey, InProgressMarker, InProgressTtl, When.NotExists);
                if (acquired)
                {
                    return new IdempotencyAcquireResult(true, false, null, null);
                }

                var existing = await db.StringGetAsync(redisKey);
                if (!existing.HasValue || existing.IsNullOrEmpty)
                {
                    // Expired between SET NX and GET; retry acquire once
                    var reacquired = await db.StringSetAsync(redisKey, InProgressMarker, InProgressTtl, When.NotExists);
                    if (reacquired)
                    {
                        return new IdempotencyAcquireResult(true, false, null, null);
                    }

                    existing = await db.StringGetAsync(redisKey);
                }

                var raw = existing.ToString();
                if (raw == InProgressMarker)
                {
                    return new IdempotencyAcquireResult(false, true, null, null);
                }

                var record = JsonSerializer.Deserialize<StoredIdempotencyRecord>(raw, JsonOptions);
                if (record is not null)
                {
                    return new IdempotencyAcquireResult(false, false, record.StatusCode, record.BodyJson);
                }

                return new IdempotencyAcquireResult(false, true, null, null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis idempotency check failed for {RedisKey}. Proceeding with DB lock protection.", redisKey);
                return new IdempotencyAcquireResult(true, false, null, null);
            }
        }

        public async Task CompleteAsync(string operation, string key, int statusCode, object responseBody, CancellationToken cancellationToken = default)
        {
            var redisKey = BuildKey(operation, key);

            try
            {
                var db = _redis.GetDatabase();
                var bodyJson = JsonSerializer.Serialize(responseBody, JsonOptions);
                var record = new StoredIdempotencyRecord(statusCode, bodyJson);
                var serializedRecord = JsonSerializer.Serialize(record, JsonOptions);
                await db.StringSetAsync(redisKey, serializedRecord, CompletedTtl);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis idempotency save failed for {RedisKey}.", redisKey);
            }
        }

        public async Task ReleaseAsync(string operation, string key, CancellationToken cancellationToken = default)
        {
            var redisKey = BuildKey(operation, key);

            try
            {
                var db = _redis.GetDatabase();
                var existing = await db.StringGetAsync(redisKey);
                if (existing.HasValue && existing.ToString() == InProgressMarker)
                {
                    await db.KeyDeleteAsync(redisKey);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis idempotency release failed for {RedisKey}.", redisKey);
            }
        }
    }
}
