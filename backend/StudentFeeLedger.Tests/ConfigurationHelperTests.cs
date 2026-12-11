using backend_asp_template.Helpers.Configuration;
using Microsoft.Extensions.Configuration;

namespace StudentFeeLedger.Tests;

public class ConfigurationHelperTests
{
    [Fact]
    public void ResolvePostgresConnectionString_PrefersConnectionStringsDefaultConnection()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=pg.internal;Port=5432;Database=ledger;Username=app;Password=secret",
                ["DATABASE_URL"] = "postgres://other:pass@otherhost:5432/otherdb"
            })
            .Build();

        var result = ConfigurationHelper.ResolvePostgresConnectionString(config);

        Assert.Equal("Host=pg.internal;Port=5432;Database=ledger;Username=app;Password=secret", result);
    }

    [Fact]
    public void ResolvePostgresConnectionString_ParsesDatabaseUrlUri()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DATABASE_URL"] = "postgres://ledger_user:p%40ss@db.local:5433/student_ledger"
            })
            .Build();

        var result = ConfigurationHelper.ResolvePostgresConnectionString(config);

        Assert.Equal("Host=db.local;Port=5433;Database=student_ledger;Username=ledger_user;Password=p@ss", result);
    }

    [Fact]
    public void ResolvePostgresConnectionString_FallsBackToLegacyDbEnvKeys()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DatabaseInfo"] = "Host={DB_HOST}; Database={DB_NAME}; Username={DB_USER}; Password={DB_PASS}",
                ["DB_HOST"] = "localhost:5432",
                ["DB_NAME"] = "ledger_dev",
                ["DB_USER"] = "postgres",
                ["DB_PASS"] = "pgpass"
            })
            .Build();

        var result = ConfigurationHelper.ResolvePostgresConnectionString(config);

        Assert.Equal("Host=localhost;Port=5432;Database=ledger_dev;Username=postgres;Password=pgpass", result);
    }

    [Fact]
    public void ResolveRedisConnectionString_PrefersConnectionStringsRedis()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Redis"] = "redis-prod:6379,password=topsecret",
                ["REDIS_URL"] = "redis://other:6379"
            })
            .Build();

        var result = ConfigurationHelper.ResolveRedisConnectionString(config);

        Assert.Equal("redis-prod:6379,password=topsecret", result);
    }

    [Fact]
    public void ResolveRedisConnectionString_ParsesRedisUrlAndSsl()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["REDIS_URL"] = "rediss://default:mysecret@cache.internal:6380"
            })
            .Build();

        var result = ConfigurationHelper.ResolveRedisConnectionString(config);

        Assert.Equal("cache.internal:6380,password=mysecret,ssl=true", result);
    }

    [Fact]
    public void ResolveRedisConnectionString_DefaultsToLocalhost6379()
    {
        var originalRedisUrl = Environment.GetEnvironmentVariable("REDIS_URL");
        try
        {
            Environment.SetEnvironmentVariable("REDIS_URL", null);
            var config = new ConfigurationBuilder().Build();

            var result = ConfigurationHelper.ResolveRedisConnectionString(config);

            Assert.Equal("localhost:6379", result);
        }
        finally
        {
            Environment.SetEnvironmentVariable("REDIS_URL", originalRedisUrl);
        }
    }
}
