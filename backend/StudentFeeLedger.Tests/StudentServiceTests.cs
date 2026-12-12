using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Repositories;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace StudentFeeLedger.Tests;

public class StudentServiceTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    private static StudentService CreateService(AppDbContext db) =>
        new(new StudentRepository(db), new BranchRepository(db), new ProgramRepository(db));

    private static async Task<(Branch Branch1, Branch Branch2, backend.Models.Entities.Program Program1, backend.Models.Entities.Program Program2, Course C1, Course C2, Course OtherCourse)> SeedMasterDataAsync(AppDbContext db)
    {
        var b1 = new Branch { Code = "001", Name = "Dhaka Main" };
        var b2 = new Branch { Code = "002", Name = "Chattogram" };
        db.Branches.AddRange(b1, b2);

        var p1 = new backend.Models.Entities.Program { Name = "Web Dev" };
        var p2 = new backend.Models.Entities.Program { Name = "Data Science" };
        db.Programs.AddRange(p1, p2);
        await db.SaveChangesAsync();

        var c1 = new Course { ProgramId = p1.Id, Name = "HTML & CSS", Fee = 5000 };
        var c2 = new Course { ProgramId = p1.Id, Name = "React", Fee = 10000 };
        var other = new Course { ProgramId = p2.Id, Name = "Python", Fee = 8000 };
        db.Courses.AddRange(c1, c2, other);
        await db.SaveChangesAsync();

        return (b1, b2, p1, p2, c1, c2, other);
    }

    [Fact]
    public async Task EnrollStudentAsync_SnapshotsFeesAndComputesDiscountAndPayable()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_SnapshotsFeesAndComputesDiscountAndPayable));
        var (b1, _, p1, _, c1, c2, _) = await SeedMasterDataAsync(db);
        var service = CreateService(db);

        var enrolled = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Rahim Uddin",
            Mobile = "01711223344",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id, c2.Id },
            DiscountPercent = 10m
        });

        Assert.True(enrolled.Success);
        Assert.Equal(201, enrolled.StatusCode);
        Assert.Equal("Rahim Uddin", enrolled.Data.Name);
        Assert.Equal("01711223344", enrolled.Data.Mobile);
        Assert.Equal(15000, enrolled.Data.TotalFee);
        Assert.Equal(1500, enrolled.Data.TotalDiscount);
        Assert.Equal(13500, enrolled.Data.TotalPayable);
        Assert.Equal(0, enrolled.Data.TotalPaid);
        Assert.Equal(13500, enrolled.Data.Due);
        Assert.Equal(2, enrolled.Data.Courses.Count);

        c1.Fee = 9000;
        await db.SaveChangesAsync();

        var fetched = await service.GetStudentByIdAsync(enrolled.Data.Id);
        Assert.True(fetched.Success);
        Assert.Equal(15000, fetched.Data.TotalFee);
        Assert.Equal(5000, fetched.Data.Courses[0].Fee);
    }

    [Fact]
    public async Task EnrollStudentAsync_Returns409OnDuplicateMobileAndProgram()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_Returns409OnDuplicateMobileAndProgram));
        var (b1, b2, p1, _, c1, _, _) = await SeedMasterDataAsync(db);
        var service = CreateService(db);

        await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Karim",
            Mobile = "01800000000",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id },
            DiscountPercent = 0m
        });

        var dup = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Karim Duplicate",
            Mobile = "01800000000",
            BranchId = b2.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id },
            DiscountPercent = 0m
        });
        Assert.False(dup.Success);
        Assert.Equal(409, dup.StatusCode);
    }

    [Fact]
    public async Task EnrollStudentAsync_Returns400WhenCourseBelongsToDifferentProgram()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_Returns400WhenCourseBelongsToDifferentProgram));
        var (b1, _, p1, _, c1, _, otherCourse) = await SeedMasterDataAsync(db);
        var service = CreateService(db);

        var result = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Salma",
            Mobile = "01900000000",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id, otherCourse.Id },
            DiscountPercent = 0m
        });

        Assert.False(result.Success);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task GetAllStudentsAsync_ComputesPaidExcludingReversedAndSupportsPaginationAndSearch()
    {
        await using var db = CreateInMemoryDb(nameof(GetAllStudentsAsync_ComputesPaidExcludingReversedAndSupportsPaginationAndSearch));
        var (b1, b2, p1, p2, c1, _, otherCourse) = await SeedMasterDataAsync(db);
        var service = CreateService(db);

        var s1 = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Nadia Akter",
            Mobile = "01711111111",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id },
            DiscountPercent = 0m
        });

        await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Tariq Hasan",
            Mobile = "01822222222",
            BranchId = b2.Id,
            ProgramId = p2.Id,
            CourseIds = new List<long> { otherCourse.Id },
            DiscountPercent = 0m
        });

        var pValid = new Payment
        {
            ReceiptNumber = "0010000001",
            StudentId = s1.Data.Id,
            BranchId = b1.Id,
            Amount = 2000,
            ReceivedAt = DateTime.UtcNow.AddMinutes(-10)
        };
        var pReversed = new Payment
        {
            ReceiptNumber = "0010000002",
            StudentId = s1.Data.Id,
            BranchId = b1.Id,
            Amount = 1000,
            ReceivedAt = DateTime.UtcNow.AddMinutes(-5)
        };
        db.Payments.AddRange(pValid, pReversed);
        await db.SaveChangesAsync();

        db.PaymentReversals.Add(new PaymentReversal
        {
            PaymentId = pReversed.Id,
            BranchId = b1.Id,
            Reason = "Wrong entry",
            ReversedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var all = await service.GetAllStudentsAsync(1, 10, null);
        Assert.True(all.Success);
        Assert.Equal(2, all.Data.Count);
        Assert.Equal(1, all.Data.Page);
        Assert.Equal(10, all.Data.PerPage);
        Assert.Equal(1, all.Data.Pages);
        Assert.Equal(2, all.Data.Rows.Count);

        var page1 = await service.GetAllStudentsAsync(1, 1, null);
        Assert.Equal(2, page1.Data.Count);
        Assert.Equal(2, page1.Data.Pages);
        Assert.Single(page1.Data.Rows);

        var page2 = await service.GetAllStudentsAsync(2, 1, null);
        Assert.Single(page2.Data.Rows);
        Assert.NotEqual(page1.Data.Rows[0].Id, page2.Data.Rows[0].Id);

        var nadia = all.Data.Rows.Single(x => x.Id == s1.Data.Id);
        Assert.Equal(2000, nadia.TotalPaid);
        Assert.Equal(3000, nadia.Due);

        var byName = await service.GetAllStudentsAsync(1, 10, "nadia");
        Assert.Single(byName.Data.Rows);
        Assert.Equal("Nadia Akter", byName.Data.Rows[0].Name);

        var byMobile = await service.GetAllStudentsAsync(1, 10, "018222");
        Assert.Single(byMobile.Data.Rows);
        Assert.Equal("Tariq Hasan", byMobile.Data.Rows[0].Name);

        var detail = await service.GetStudentByIdAsync(s1.Data.Id);
        Assert.True(detail.Success);
        Assert.Equal(2, detail.Data.Payments.Count);
        Assert.False(detail.Data.Payments[0].IsReversed);
        Assert.True(detail.Data.Payments[1].IsReversed);
        Assert.Equal("Wrong entry", detail.Data.Payments[1].Reversal?.Reason);
    }

    [Fact]
    public async Task GetStudentByIdAsync_Returns404WhenMissing()
    {
        await using var db = CreateInMemoryDb(nameof(GetStudentByIdAsync_Returns404WhenMissing));
        var service = CreateService(db);

        var result = await service.GetStudentByIdAsync(999);
        Assert.False(result.Success);
        Assert.Equal(404, result.StatusCode);
    }

    [Fact]
    public async Task EnrollStudentAsync_ValidatesRequestBoundariesAndClampsPagination()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_ValidatesRequestBoundariesAndClampsPagination));
        var (b1, _, p1, _, c1, _, _) = await SeedMasterDataAsync(db);
        var service = CreateService(db);

        Assert.Equal(400, (await service.EnrollStudentAsync(null!)).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = " ", Mobile = "01711000001", BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = new string('N', 151), Mobile = "01711000001", BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = " ", BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = new string('9', 21), BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = 0, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(404, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = 999, ProgramId = p1.Id, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = b1.Id, ProgramId = 0, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(404, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = b1.Id, ProgramId = 999, CourseIds = new() { c1.Id } })).StatusCode);
        Assert.Equal(400, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() })).StatusCode);
        Assert.Equal(404, (await service.EnrollStudentAsync(new EnrollStudentRequest { Name = "Arif", Mobile = "01711000001", BranchId = b1.Id, ProgramId = p1.Id, CourseIds = new() { 9999 } })).StatusCode);

        var okMaxLengths = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = new string('S', 150),
            Mobile = new string('1', 20),
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new() { c1.Id },
            DiscountPercent = 0m
        });
        Assert.True(okMaxLengths.Success);
        Assert.Equal(201, okMaxLengths.StatusCode);

        var clampedLow = await service.GetAllStudentsAsync(0, 0, null);
        Assert.True(clampedLow.Success);
        Assert.Equal("1", clampedLow.Data.Page.ToString());

        var clampedHigh = await service.GetAllStudentsAsync(-5, 1000, null);
        Assert.True(clampedHigh.Success);
        Assert.Equal(1, clampedHigh.Data.Page);
        Assert.InRange(clampedHigh.Data.PerPage, 1, 100);
    }
}
