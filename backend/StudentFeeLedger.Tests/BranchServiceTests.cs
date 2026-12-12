using backend.Helpers.Constants;
using backend.Models;
using backend.Models.DTOs;
using backend.Repositories;
using backend.Services;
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
        var service = new BranchService(new BranchRepository(db), cache);

        var first = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main" });
        var second = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Chattogram" });

        Assert.True(first.Success);
        Assert.Equal(201, first.StatusCode);
        Assert.Equal("001", first.Data.Code);

        Assert.True(second.Success);
        Assert.Equal("002", second.Data.Code);

        var counters = await db.BranchReceiptCounters.ToListAsync();
        Assert.Equal(2, counters.Count);
        Assert.All(counters, c => Assert.Equal(0L, c.LastSequence));

        Assert.Equal(2, cache.RemovedKeys.Count(k => k == CacheKeys.BranchesAll));
    }

    [Fact]
    public async Task CreateBranchAsync_UsesExplicitValid3DigitCode()
    {
        await using var db = CreateInMemoryDb(nameof(CreateBranchAsync_UsesExplicitValid3DigitCode));
        var service = new BranchService(new BranchRepository(db), new InMemoryCacheService());

        var branch = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Sylhet", Code = "015" });

        Assert.True(branch.Success);
        Assert.Equal(201, branch.StatusCode);
        Assert.Equal("015", branch.Data.Code);
        Assert.Equal("Sylhet", branch.Data.Name);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("1234")]
    [InlineData("abc")]
    public async Task CreateBranchAsync_Returns400OnInvalidCodeFormat(string invalidCode)
    {
        await using var db = CreateInMemoryDb($"{nameof(CreateBranchAsync_Returns400OnInvalidCodeFormat)}_{invalidCode}");
        var service = new BranchService(new BranchRepository(db), new InMemoryCacheService());

        var result = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Test Branch", Code = invalidCode });

        Assert.False(result.Success);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task CreateBranchAsync_Returns409OnDuplicateNameOrCode()
    {
        await using var db = CreateInMemoryDb(nameof(CreateBranchAsync_Returns409OnDuplicateNameOrCode));
        var service = new BranchService(new BranchRepository(db), new InMemoryCacheService());

        await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main", Code = "001" });

        var dupName = await service.CreateBranchAsync(new CreateBranchRequest { Name = "dhaka main", Code = "002" });
        Assert.False(dupName.Success);
        Assert.Equal(409, dupName.StatusCode);

        var dupCode = await service.CreateBranchAsync(new CreateBranchRequest { Name = "Mirpur", Code = "001" });
        Assert.False(dupCode.Success);
        Assert.Equal(409, dupCode.StatusCode);
    }

    [Fact]
    public async Task GetAllBranchesAsync_UsesReadThroughRedisCache()
    {
        await using var db = CreateInMemoryDb(nameof(GetAllBranchesAsync_UsesReadThroughRedisCache));
        var cache = new InMemoryCacheService();
        var service = new BranchService(new BranchRepository(db), cache);

        await service.CreateBranchAsync(new CreateBranchRequest { Name = "Dhaka Main", Code = "001" });

        var firstFetch = await service.GetAllBranchesAsync();
        Assert.True(firstFetch.Success);
        Assert.Single(firstFetch.Data);
        Assert.Equal(1, cache.SetCount);

        db.Branches.Add(new backend.Models.Entities.Branch { Code = "002", Name = "Uncached Branch" });
        await db.SaveChangesAsync();

        var secondFetch = await service.GetAllBranchesAsync();
        Assert.True(secondFetch.Success);
        Assert.Single(secondFetch.Data);
        Assert.Equal(2, cache.GetCount);
        Assert.Equal(1, cache.SetCount);
    }
}
