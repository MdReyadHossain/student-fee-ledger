using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Repositories;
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
        var service = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());

        var p1 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 3000 }, "k1");
        var p2 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "k2");
        var p3 = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 5000 }, "k3");

        Assert.True(p1.Success);
        Assert.Equal(201, p1.StatusCode);
        Assert.Equal("0010000001", p1.Data.ReceiptNumber);
        Assert.Equal("0010000002", p2.Data.ReceiptNumber);
        Assert.Equal("0020000001", p3.Data.ReceiptNumber);
    }

    [Fact]
    public async Task CollectPaymentAsync_Returns422OnOverpaymentAndLeavesSequenceGapless()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_Returns422OnOverpaymentAndLeavesSequenceGapless));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var idemp = new InMemoryIdempotencyService();
        var service = new PaymentService(new PaymentRepository(db), idemp);

        await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 3000 }, "ok-1");

        var over = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2001 }, "over-1");
        Assert.False(over.Success);
        Assert.Equal(422, over.StatusCode);
        Assert.Contains("idemp:payment:over-1", idemp.ReleasedKeys);

        var next = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "ok-2");
        Assert.True(next.Success);
        Assert.Equal("0010000002", next.Data.ReceiptNumber);
    }

    [Fact]
    public async Task CollectPaymentAsync_ReplaysCachedResponseOnDuplicateIdempotencyKey()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_ReplaysCachedResponseOnDuplicateIdempotencyKey));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var service = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());

        var first = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "dup-key");
        var replay = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 2000 }, "dup-key");

        Assert.True(first.Success);
        Assert.Equal(201, first.StatusCode);
        Assert.True(replay.Success);
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal("0010000001", replay.Data.ReceiptNumber);
        Assert.Equal(1, await db.Payments.CountAsync());
    }

    [Fact]
    public async Task CollectPaymentAsync_Returns409WhenIdempotencyKeyInProgress()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_Returns409WhenIdempotencyKeyInProgress));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var idemp = new InMemoryIdempotencyService();
        idemp.SeedInProgress("payment", "inflight-1");
        var service = new PaymentService(new PaymentRepository(db), idemp);

        var result = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 1000 }, "inflight-1");
        Assert.False(result.Success);
        Assert.Equal(409, result.StatusCode);
    }

    [Fact]
    public async Task ReversePaymentAsync_RecordsUnderOriginalBranchRejectsSecondReversalAndNeverReusesReceipt()
    {
        await using var db = CreateInMemoryDb(nameof(ReversePaymentAsync_RecordsUnderOriginalBranchRejectsSecondReversalAndNeverReusesReceipt));
        var (b1, b2, student) = await SeedStudentAsync(db, 5000);
        var service = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());

        var paid = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 3000 }, "p1");
        Assert.Equal("0020000001", paid.Data.ReceiptNumber);

        var reversal = await service.ReversePaymentAsync(paid.Data.Id, new ReversePaymentRequest { Reason = "Cashier typo" }, "rev-1");
        Assert.True(reversal.Success);
        Assert.Equal(201, reversal.StatusCode);
        Assert.Equal(b2.Id, reversal.Data.BranchId);
        Assert.Equal(3000, reversal.Data.Amount);
        Assert.Equal("Cashier typo", reversal.Data.Reason);

        var secondReversal = await service.ReversePaymentAsync(paid.Data.Id, new ReversePaymentRequest { Reason = "Duplicate" }, "rev-2");
        Assert.False(secondReversal.Success);
        Assert.Equal(409, secondReversal.StatusCode);

        var nextPaid = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b2.Id, Amount = 5000 }, "p2");
        Assert.True(nextPaid.Success);
        Assert.Equal("0020000002", nextPaid.Data.ReceiptNumber);
    }

    [Fact]
    public async Task CollectPaymentAsync_Returns422WhenReceiptSequenceLimit9999999Reached()
    {
        await using var db = CreateInMemoryDb(nameof(CollectPaymentAsync_Returns422WhenReceiptSequenceLimit9999999Reached));
        var (b1, _, student) = await SeedStudentAsync(db, 5000);
        var counter = await db.BranchReceiptCounters.SingleAsync(c => c.BranchId == b1.Id);
        counter.LastSequence = 9999999;
        await db.SaveChangesAsync();

        var service = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());
        var result = await service.CollectPaymentAsync(student.Id, new CollectPaymentRequest { BranchId = b1.Id, Amount = 1000 }, "seq-max");

        Assert.False(result.Success);
        Assert.Equal(422, result.StatusCode);
    }

    [Fact]
    public async Task ReversePaymentAsync_Returns400And404ForInvalidOrMissingPayment()
    {
        await using var db = CreateInMemoryDb(nameof(ReversePaymentAsync_Returns400And404ForInvalidOrMissingPayment));
        var service = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());

        Assert.Equal(400, (await service.ReversePaymentAsync(0, new ReversePaymentRequest { Reason = "Refund" }, "r0")).StatusCode);
        Assert.Equal(404, (await service.ReversePaymentAsync(99999, new ReversePaymentRequest { Reason = "Refund" }, "r404")).StatusCode);
    }
}
