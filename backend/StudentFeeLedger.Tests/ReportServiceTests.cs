using backend.Helpers.Utils;
using backend.Models;
using backend.Models.Entities;
using backend.Repositories;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace StudentFeeLedger.Tests;

public class ReportServiceTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    private static ReportService CreateService(AppDbContext db) =>
        new(new BranchRepository(db), new ReportRepository(db));

    [Fact]
    public async Task GetDailyCollectionAsync_RespectsAsiaDhakaBoundariesAndImmutabilityAcrossDates()
    {
        await using var db = CreateInMemoryDb(nameof(GetDailyCollectionAsync_RespectsAsiaDhakaBoundariesAndImmutabilityAcrossDates));
        var branch1 = new Branch { Code = "001", Name = "Dhaka Main" };
        var branch2 = new Branch { Code = "002", Name = "Chattogram" };
        db.Branches.AddRange(branch1, branch2);

        var program = new backend.Models.Entities.Program { Name = "Web Dev" };
        db.Programs.Add(program);
        await db.SaveChangesAsync();

        var student = new Student
        {
            Name = "Mahmud",
            Mobile = "01712345678",
            EnrolledBranchId = branch1.Id,
            ProgramId = program.Id,
            TotalFee = 10000,
            TotalDiscount = 0,
            TotalPayable = 10000
        };
        db.Students.Add(student);
        await db.SaveChangesAsync();

        // 2026-12-10 18:00 UTC == 2026-12-11 00:00 Asia/Dhaka (counts on 2026-12-11)
        var pDec11Start = new Payment
        {
            ReceiptNumber = "0010000001",
            StudentId = student.Id,
            BranchId = branch1.Id,
            Amount = 3000,
            ReceivedAt = new DateTime(2026, 12, 10, 18, 0, 0, DateTimeKind.Utc)
        };
        // 2026-12-10 17:59 UTC == 2026-12-10 23:59 Asia/Dhaka (counts on 2026-12-10, NOT 2026-12-11)
        var pDec10End = new Payment
        {
            ReceiptNumber = "0010000002",
            StudentId = student.Id,
            BranchId = branch1.Id,
            Amount = 1500,
            ReceivedAt = new DateTime(2026, 12, 10, 17, 59, 0, DateTimeKind.Utc)
        };
        // Other branch payment on 2026-12-11 (must not appear in branch1 report)
        var pOtherBranch = new Payment
        {
            ReceiptNumber = "0020000001",
            StudentId = student.Id,
            BranchId = branch2.Id,
            Amount = 2000,
            ReceivedAt = new DateTime(2026, 12, 11, 5, 0, 0, DateTimeKind.Utc)
        };
        db.Payments.AddRange(pDec11Start, pDec10End, pOtherBranch);
        await db.SaveChangesAsync();

        // Reverse pDec11Start on 2026-12-12 (2026-12-12 10:00 Asia/Dhaka = 04:00 UTC)
        db.PaymentReversals.Add(new PaymentReversal
        {
            PaymentId = pDec11Start.Id,
            BranchId = branch1.Id,
            Reason = "Mistake",
            ReversedAt = new DateTime(2026, 12, 12, 4, 0, 0, DateTimeKind.Utc)
        });
        await db.SaveChangesAsync();

        var service = CreateService(db);

        // Dec 11 remains immutable: collected 3000, reversed 0, net 3000
        var dec11 = await service.GetDailyCollectionAsync(branch1.Id, "2026-12-11");
        Assert.True(dec11.Success);
        Assert.Equal("2026-12-11", dec11.Data.Date);
        Assert.Equal(3000, dec11.Data.TotalCollected);
        Assert.Equal(0, dec11.Data.TotalReversed);
        Assert.Equal(3000, dec11.Data.NetCollection);
        Assert.Single(dec11.Data.Payments);
        Assert.Empty(dec11.Data.Reversals);

        // Dec 12 records the reversal: collected 0, reversed 3000, net -3000
        var dec12 = await service.GetDailyCollectionAsync(branch1.Id, "2026-12-12");
        Assert.True(dec12.Success);
        Assert.Equal(0, dec12.Data.TotalCollected);
        Assert.Equal(3000, dec12.Data.TotalReversed);
        Assert.Equal(-3000, dec12.Data.NetCollection);
        Assert.Empty(dec12.Data.Payments);
        Assert.Single(dec12.Data.Reversals);
        Assert.Equal("0010000001", dec12.Data.Reversals[0].OriginalReceiptNumber);
    }

    [Fact]
    public async Task GetDailyCollectionAsync_DefaultsToDhakaTodayAndValidatesInputs()
    {
        await using var db = CreateInMemoryDb(nameof(GetDailyCollectionAsync_DefaultsToDhakaTodayAndValidatesInputs));
        var branch = new Branch { Code = "001", Name = "Dhaka Main" };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();

        var service = CreateService(db);

        var todayReport = await service.GetDailyCollectionAsync(branch.Id, null);
        Assert.True(todayReport.Success);
        Assert.Equal(DhakaTimeHelper.GetDhakaTodayDateString(), todayReport.Data.Date);

        var badDate = await service.GetDailyCollectionAsync(branch.Id, "12-12-2026");
        Assert.False(badDate.Success);
        Assert.Equal(400, badDate.StatusCode);

        var missingBranch = await service.GetDailyCollectionAsync(999, "2026-12-12");
        Assert.False(missingBranch.Success);
        Assert.Equal(404, missingBranch.StatusCode);
    }

    [Fact]
    public async Task GetBranchDueReportAsync_GroupsEnrolledStudentsByProgramAndCountsPaymentsFromAnyBranch()
    {
        await using var db = CreateInMemoryDb(nameof(GetBranchDueReportAsync_GroupsEnrolledStudentsByProgramAndCountsPaymentsFromAnyBranch));
        var branch1 = new Branch { Code = "001", Name = "Dhaka Main" };
        var branch2 = new Branch { Code = "002", Name = "Chattogram" };
        db.Branches.AddRange(branch1, branch2);

        var progA = new backend.Models.Entities.Program { Name = "Alpha Program" };
        var progB = new backend.Models.Entities.Program { Name = "Beta Program" };
        db.Programs.AddRange(progA, progB);
        await db.SaveChangesAsync();

        // Enrolled in branch1
        var s1 = new Student { Name = "S1", Mobile = "01700000001", EnrolledBranchId = branch1.Id, ProgramId = progA.Id, TotalFee = 5000, TotalPayable = 5000 };
        var s2 = new Student { Name = "S2", Mobile = "01700000002", EnrolledBranchId = branch1.Id, ProgramId = progA.Id, TotalFee = 5000, TotalPayable = 5000 };
        var s3 = new Student { Name = "S3", Mobile = "01700000003", EnrolledBranchId = branch1.Id, ProgramId = progB.Id, TotalFee = 8000, TotalPayable = 8000 };
        // Enrolled in branch2 (must NOT be included in branch1 due report)
        var sOther = new Student { Name = "SOther", Mobile = "01700000004", EnrolledBranchId = branch2.Id, ProgramId = progA.Id, TotalFee = 5000, TotalPayable = 5000 };

        db.Students.AddRange(s1, s2, s3, sOther);
        await db.SaveChangesAsync();

        // s1 paid in full at branch2; s2 paid 2000 active + 1000 reversed
        var p1 = new Payment { ReceiptNumber = "0020000001", StudentId = s1.Id, BranchId = branch2.Id, Amount = 5000, ReceivedAt = DateTime.UtcNow };
        var p2 = new Payment { ReceiptNumber = "0010000001", StudentId = s2.Id, BranchId = branch1.Id, Amount = 2000, ReceivedAt = DateTime.UtcNow };
        var p3Rev = new Payment { ReceiptNumber = "0010000002", StudentId = s2.Id, BranchId = branch1.Id, Amount = 1000, ReceivedAt = DateTime.UtcNow };
        db.Payments.AddRange(p1, p2, p3Rev);
        await db.SaveChangesAsync();

        db.PaymentReversals.Add(new PaymentReversal { PaymentId = p3Rev.Id, BranchId = branch1.Id, Reason = "Error", ReversedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var res = await service.GetBranchDueReportAsync(branch1.Id);

        Assert.True(res.Success);
        Assert.Equal(200, res.StatusCode);
        Assert.Equal(3, res.Data.TotalStudents);
        Assert.Equal(2, res.Data.StudentsWithDue); // s2 (3000 due) and s3 (8000 due)
        Assert.Equal(18000, res.Data.GrandTotalPayable);
        Assert.Equal(7000, res.Data.GrandTotalPaid);
        Assert.Equal(11000, res.Data.GrandTotalDue);

        Assert.Equal(2, res.Data.Programs.Count);
        var alpha = res.Data.Programs[0];
        Assert.Equal("Alpha Program", alpha.ProgramName);
        Assert.Equal(2, alpha.TotalStudents);
        Assert.Equal(1, alpha.StudentsWithDue);
        Assert.Equal(10000, alpha.TotalPayable);
        Assert.Equal(7000, alpha.TotalPaid);
        Assert.Equal(3000, alpha.TotalDue);

        var beta = res.Data.Programs[1];
        Assert.Equal("Beta Program", beta.ProgramName);
        Assert.Equal(1, beta.TotalStudents);
        Assert.Equal(1, beta.StudentsWithDue);
        Assert.Equal(8000, beta.TotalDue);
    }
}
