using System;
using backend_asp_template.Helpers.Constants;
using Microsoft.Extensions.Configuration;

namespace backend_asp_template.Helpers.Configuration
{
    /// <summary>
    /// Resolves PostgreSQL and Redis connection strings from environment variables,
    /// .NET configuration sections, or legacy .env keys.
    /// </summary>
    public static class ConfigurationHelper
    {
        public const string DefaultPostgresConnectionString =
            "Host=localhost;Port=5432;Database=student_fee_ledger;Username=postgres;Password=postgres";

        public const string DefaultRedisConnectionString = "localhost:6379";

        public static string ResolvePostgresConnectionString(IConfiguration configuration)
        {
            var defaultConn = configuration.GetConnectionString("DefaultConnection");
            if (IsValidConnectionString(defaultConn))
            {
                return defaultConn!;
            }

            var databaseUrl = GetSetting(configuration, "DATABASE_URL");
            if (!string.IsNullOrWhiteSpace(databaseUrl))
            {
                return ConvertPostgresUriIfNeeded(databaseUrl);
            }

            var legacyConn = configuration.GetConnectionString(CoreConstant.DB_CONNECTION_STRING);
            if (IsValidConnectionString(legacyConn))
            {
                return legacyConn!;
            }

            var host = GetSetting(configuration, CoreConstant.ENV_DB_HOST);
            var database = GetSetting(configuration, CoreConstant.ENV_DB_NAME);
            var username = GetSetting(configuration, CoreConstant.ENV_DB_USER);
            var password = GetSetting(configuration, CoreConstant.ENV_DB_PASS);

            if (!string.IsNullOrWhiteSpace(host) &&
                !string.IsNullOrWhiteSpace(database) &&
                !string.IsNullOrWhiteSpace(username))
            {
                var (hostName, port) = SplitHostAndPort(host, "5432");
                return $"Host={hostName};Port={port};Database={database};Username={username};Password={password ?? string.Empty}";
            }

            return DefaultPostgresConnectionString;
        }

        public static string ResolveRedisConnectionString(IConfiguration configuration)
        {
            var redisConn = configuration.GetConnectionString("Redis");
            if (!string.IsNullOrWhiteSpace(redisConn))
            {
                return redisConn;
            }

            var redisUrl = GetSetting(configuration, "REDIS_URL");
            if (!string.IsNullOrWhiteSpace(redisUrl))
            {
                return ConvertRedisUriIfNeeded(redisUrl);
            }

            return DefaultRedisConnectionString;
        }

        private static string? GetSetting(IConfiguration configuration, string key)
        {
            var value = configuration[key];
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return Environment.GetEnvironmentVariable(key);
        }

        private static bool IsValidConnectionString(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) && !value.Contains("{DB_HOST}", StringComparison.Ordinal);
        }

        private static (string Host, string Port) SplitHostAndPort(string hostValue, string defaultPort)
        {
            var parts = hostValue.Split(':', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[1]))
            {
                return (parts[0], parts[1]);
            }

            return (hostValue.Trim(), defaultPort);
        }

        private static string ConvertPostgresUriIfNeeded(string value)
        {
            if (!value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
                !value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }

            var uri = new Uri(value);
            var userInfo = uri.UserInfo.Split(':', 2);
            var username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty;
            var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
            var database = uri.AbsolutePath.TrimStart('/');
            var port = uri.Port > 0 ? uri.Port : 5432;

            return $"Host={uri.Host};Port={port};Database={database};Username={username};Password={password}";
        }

        private static string ConvertRedisUriIfNeeded(string value)
        {
            if (!value.StartsWith("redis://", StringComparison.OrdinalIgnoreCase) &&
                !value.StartsWith("rediss://", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }

            var uri = new Uri(value);
            var port = uri.Port > 0 ? uri.Port : 6379;
            var ssl = uri.Scheme.Equals("rediss", StringComparison.OrdinalIgnoreCase);
            var userInfo = uri.UserInfo.Split(':', 2);
            var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;

            var connection = $"{uri.Host}:{port}";
            if (!string.IsNullOrEmpty(password))
            {
                connection += $",password={password}";
            }

            if (ssl)
            {
                connection += ",ssl=true";
            }

            return connection;
        }
    }
}
