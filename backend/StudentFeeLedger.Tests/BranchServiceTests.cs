using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Exceptions;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace StudentFeeLedger.Tests;

public class BranchServiceTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateBranchAsync_AutoAssigns3DigitCodeInitializesCounterAndInvalidatesCache()
    {
        await using var db = CreateInMemoryDb(nameof(CreateBranchAsync_AutoAssigns3DigitCodeInitializesCounterAndInvalidatesCache));
        var cache = new InMemoryCacheService();
        var service = new BranchService(db, cache);

        var first = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main" });
        var second = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Chattogram" });

        Assert.Equal("001", first.Code);
        Assert.Equal("002", second.Code);

        var counters = await db.BranchReceiptCounters.ToListAsync();
        Assert.Equal(2, counters.Count);
        Assert.All(counters, c => Assert.Equal(0L, c.LastSequence));

        Assert.Equal(2, cache.RemovedKeys.Count(k => k == CacheKeys.BranchesAll));
    }

    [Fact]
    public async Task CreateBranchAsync_UsesExplicitValid3DigitCode()
    {
        await using var db = CreateInMemoryDb(nameof(CreateBranchAsync_UsesExplicitValid3DigitCode));
        var cache = new InMemoryCacheService();
        var service = new BranchService(db, cache);

        var branch = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Sylhet", Code = "015" });

        Assert.Equal("015", branch.Code);
        Assert.Equal("Sylhet", branch.Name);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("1234")]
    [InlineData("abc")]
    public async Task CreateBranchAsync_ThrowsBadRequestOnInvalidCodeFormat(string invalidCode)
    {
        await using var db = CreateInMemoryDb($"{nameof(CreateBranchAsync_ThrowsBadRequestOnInvalidCodeFormat)}_{invalidCode}");
        var service = new BranchService(db, new InMemoryCacheService());

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateBranchAsync(new CreateBranchRequest { Name = "Test Branch", Code = invalidCode }));
    }

    [Fact]
    public async Task CreateBranchAsync_ThrowsConflictOnDuplicateNameOrCode()
    {
        await using var db = CreateInMemoryDb(nameof(CreateBranchAsync_ThrowsConflictOnDuplicateNameOrCode));
        var service = new BranchService(db, new InMemoryCacheService());

        await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main", Code = "001" });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateBranchAsync(new CreateBranchRequest { Name = "dhaka main", Code = "002" }));

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateBranchAsync(new CreateBranchRequest { Name = "Mirpur", Code = "001" }));
    }

    [Fact]
    public async Task GetAllBranchesAsync_UsesReadThroughRedisCache()
    {
        var dbName = nameof(GetAllBranchesAsync_UsesReadThroughRedisCache);
        await using var db = CreateInMemoryDb(dbName);
        var cache = new InMemoryCacheService();
        var service = new BranchService(db, cache);

        await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main", Code = "001" });

        var firstFetch = await service.GetAllBranchesAsync();
        Assert.Single(firstFetch);
        Assert.Equal(1, cache.SetCount);

        // Mutate DB directly without cache invalidation to verify second call reads from cache
        db.Branches.Add(new backend_asp_template.Models.Entities.Branch { Code = "002", Name = "Uncached Branch" });
        await db.SaveChangesAsync();

        var secondFetch = await service.GetAllBranchesAsync();
        Assert.Single(secondFetch);
        Assert.Equal(2, cache.GetCount);
        Assert.Equal(1, cache.SetCount);
    }
}
