using backend.Helpers.Exceptions;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace StudentFeeLedger.Tests;

public class PaymentServiceTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(Branch Branch1, Branch Branch2, Student Student)> SeedStudentAsync(AppDbContext db, int totalPayable = 10000)
    {
        var b1 = new Branch { Code = "001", Name = "Dhaka Main" };
        var b2 = new Branch { Code = "002", Name = "Chattogram" };
        db.Branches.AddRange(b1, b2);
        await db.SaveChangesAsync();

        db.BranchReceiptCounters.AddRange(
            new BranchReceiptCounter { BranchId = b1.Id, LastSequence = 0 },
            new BranchReceiptCounter { BranchId = b2.Id, LastSequence = 0 });

        var program = new backend.Models.Entities.Program { Name = "Web Dev" };
        db.Programs.Add(program);
        await db.SaveChangesAsync();

        var student = new Student
        {
            Name = "Ayesha Siddika",
            Mobile = "01755555555",
            EnrolledBranchId = b1.Id,
            ProgramId = program.Id,
            DiscountPercent = 0m,
            TotalFee = totalPayable,
            TotalDiscount = 0,
            TotalPayable = totalPayable
        };
        db.Students.Add(student);
        await db.SaveChangesAsync();

        return (b1, b2, student);
    }

    [Fact]
    public async Task CollectPaymentAsync_GeneratesSequential10DigitReceiptNumbersPerBranch()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_GeneratesSequential10DigitReceiptNumbersPerBranch));
        var (b1, b2, student) = await SeedStudentAsync(db, 10000);
        var service = new PaymentService(db, new InMemoryIdempotencyService());

        var p1 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 3000 }, "k1");
        var p2 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "k2");
        var p3 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 5000 }, "k3");

        Assert.Equal("0010000001", p1.Payload!.ReceiptNumber);
        Assert.Equal("0010000002", p2.Payload!.ReceiptNumber);
        Assert.Equal("0020000001", p3.Payload!.ReceiptNumber);
    }

    [Fact]
    public async Task CollectPaymentAsync_Throws422OnOverpaymentAndLeavesSequenceGapless()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_Throws422OnOverpaymentAndLeavesSequenceGapless));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var idemp = new InMemoryIdempotencyService();
        var service = new PaymentService(db, idemp);

        await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 3000 }, "ok-1");

        await Assert.ThrowsAsync<UnprocessableEntityException>(() =>
            service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2001 }, "over-1"));

        Assert.Contains("idemp:payment:over-1", idemp.ReleasedKeys);

        var next = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "ok-2");
        Assert.Equal("0010000002", next.Payload!.ReceiptNumber);
    }

    [Fact]
    public async Task CollectPaymentAsync_ReplaysCachedResponseOnDuplicateIdempotencyKey()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_ReplaysCachedResponseOnDuplicateIdempotencyKey));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var service = new PaymentService(db, new InMemoryIdempotencyService());

        var first = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "dup-key");
        var replay = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "dup-key");

        Assert.Equal(201, first.StatusCode);
        Assert.Equal(201, replay.StatusCode);
        Assert.NotNull(replay.CachedBodyJson);
        Assert.Contains("0010000001", replay.CachedBodyJson);
        Assert.Equal(1, await db.Payments.CountAsync());
    }

    [Fact]
    public async Task CollectPaymentAsync_Throws409WhenIdempotencyKeyInProgress()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_Throws409WhenIdempotencyKeyInProgress));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var idemp = new InMemoryIdempotencyService();
        idemp.SeedInProgress("payment", "inflight-1");
        var service = new PaymentService(db, idemp);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 1000 }, "inflight-1"));
    }

    [Fact]
    public async Task ReversePaymentAsync_RecordsUnderOriginalBranchRejectsSecondReversalAndNeverReusesReceipt()
    {
        await using var db = CreateInMemoryDb(nameof(ReversePaymentAsync_RecordsUnderOriginalBranchRejectsSecondReversalAndNeverReusesReceipt));
        var (b1, b2, student) = await SeedStudentAsync(db, 5000);
        var service = new PaymentService(db, new InMemoryIdempotencyService());

        // Student enrolled at b1, paid at b2
        var paid = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 3000 }, "p1");
        Assert.Equal("0020000001", paid.Payload!.ReceiptNumber);

        var reversal = await service.ReversePaymentAsync(paid.Payload.Id, new ReversePaymentRequest { Reason = "Cashier typo" }, "rev-1");
        Assert.Equal(b2.Id, reversal.Payload!.BranchId); // Original payment's branch
        Assert.Equal(3000, reversal.Payload.Amount);
        Assert.Equal("Cashier typo", reversal.Payload.Reason);

        // Second reversal attempt must fail with 409 Conflict
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.ReversePaymentAsync(paid.Payload.Id, new ReversePaymentRequest { Reason = "Duplicate" }, "rev-2"));

        // Due restored to 5000, and next payment at b2 gets 0020000002 (never reuses 0020000001)
        var nextPaid = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 5000 }, "p2");
        Assert.Equal("0020000002", nextPaid.Payload!.ReceiptNumber);
    }
}
