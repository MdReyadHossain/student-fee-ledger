using backend.Helpers.Exceptions;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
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
        var service = new StudentService(db);

        var enrolled = await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Rahim Uddin",
            Mobile = "01711223344",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id, c2.Id },
            DiscountPercent = 10m
        });

        Assert.Equal("Rahim Uddin", enrolled.Name);
        Assert.Equal("01711223344", enrolled.Mobile);
        Assert.Equal(15000, enrolled.TotalFee);
        Assert.Equal(1500, enrolled.TotalDiscount);
        Assert.Equal(13500, enrolled.TotalPayable);
        Assert.Equal(0, enrolled.TotalPaid);
        Assert.Equal(13500, enrolled.Due);
        Assert.Equal(2, enrolled.Courses.Count);

        // Future course fee change must not affect enrolled snapshot
        c1.Fee = 9000;
        await db.SaveChangesAsync();

        var fetched = await service.GetStudentByIdAsync(enrolled.Id);
        Assert.Equal(15000, fetched.TotalFee);
        Assert.Equal(5000, fetched.Courses[0].Fee);
    }

    [Fact]
    public async Task EnrollStudentAsync_ThrowsConflictOnDuplicateMobileAndProgram()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_ThrowsConflictOnDuplicateMobileAndProgram));
        var (b1, b2, p1, _, c1, _, _) = await SeedMasterDataAsync(db);
        var service = new StudentService(db);

        await service.EnrollStudentAsync(new EnrollStudentRequest
        {
            Name = "Karim",
            Mobile = "01800000000",
            BranchId = b1.Id,
            ProgramId = p1.Id,
            CourseIds = new List<long> { c1.Id },
            DiscountPercent = 0m
        });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.EnrollStudentAsync(new EnrollStudentRequest
            {
                Name = "Karim Duplicate",
                Mobile = "01800000000",
                BranchId = b2.Id,
                ProgramId = p1.Id,
                CourseIds = new List<long> { c1.Id },
                DiscountPercent = 0m
            }));
    }

    [Fact]
    public async Task EnrollStudentAsync_ThrowsBadRequestWhenCourseBelongsToDifferentProgram()
    {
        await using var db = CreateInMemoryDb(nameof(EnrollStudentAsync_ThrowsBadRequestWhenCourseBelongsToDifferentProgram));
        var (b1, _, p1, _, c1, _, otherCourse) = await SeedMasterDataAsync(db);
        var service = new StudentService(db);

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.EnrollStudentAsync(new EnrollStudentRequest
            {
                Name = "Salma",
                Mobile = "01900000000",
                BranchId = b1.Id,
                ProgramId = p1.Id,
                CourseIds = new List<long> { c1.Id, otherCourse.Id },
                DiscountPercent = 0m
            }));
    }

    [Fact]
    public async Task GetAllStudentsAsync_ComputesPaidExcludingReversedAndSupportsSearch()
    {
        await using var db = CreateInMemoryDb(nameof(GetAllStudentsAsync_ComputesPaidExcludingReversedAndSupportsSearch));
        var (b1, b2, p1, p2, c1, _, otherCourse) = await SeedMasterDataAsync(db);
        var service = new StudentService(db);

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
            StudentId = s1.Id,
            BranchId = b1.Id,
            Amount = 2000,
            ReceivedAt = DateTime.UtcNow.AddMinutes(-10)
        };
        var pReversed = new Payment
        {
            ReceiptNumber = "0010000002",
            StudentId = s1.Id,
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
        Assert.Equal(2, all.Count);
        Assert.Equal(1, all.Page);
        Assert.Equal(10, all.PerPage);
        Assert.Equal(1, all.Pages);
        Assert.Equal(2, all.Rows.Count);

        var page1 = await service.GetAllStudentsAsync(1, 1, null);
        Assert.Equal(2, page1.Count);
        Assert.Equal(2, page1.Pages);
        Assert.Single(page1.Rows);

        var page2 = await service.GetAllStudentsAsync(2, 1, null);
        Assert.Single(page2.Rows);
        Assert.NotEqual(page1.Rows[0].Id, page2.Rows[0].Id);

        var nadia = all.Rows.Single(x => x.Id == s1.Id);
        Assert.Equal(2000, nadia.TotalPaid);
        Assert.Equal(3000, nadia.Due);

        var byName = await service.GetAllStudentsAsync(1, 10, "nadia");
        Assert.Single(byName.Rows);
        Assert.Equal("Nadia Akter", byName.Rows[0].Name);

        var byMobile = await service.GetAllStudentsAsync(1, 10, "018222");
        Assert.Single(byMobile.Rows);
        Assert.Equal("Tariq Hasan", byMobile.Rows[0].Name);

        var detail = await service.GetStudentByIdAsync(s1.Id);
        Assert.Equal(2, detail.Payments.Count);
        Assert.False(detail.Payments[0].IsReversed);
        Assert.True(detail.Payments[1].IsReversed);
        Assert.Equal("Wrong entry", detail.Payments[1].Reversal?.Reason);
    }

    [Fact]
    public async Task GetStudentByIdAsync_ThrowsNotFoundWhenMissing()
    {
        await using var db = CreateInMemoryDb(nameof(GetStudentByIdAsync_ThrowsNotFoundWhenMissing));
        var service = new StudentService(db);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetStudentByIdAsync(999));
    }
}
