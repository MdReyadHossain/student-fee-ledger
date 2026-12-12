using backend.Helpers.Constants;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Repositories;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace StudentFeeLedger.Tests;

public class ProgramServiceTests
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
    public async Task CreateProgramAsync_CreatesProgramAndCoursesAndInvalidatesCache()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_CreatesProgramAndCoursesAndInvalidatesCache));
        var cache = new InMemoryCacheService();
        var service = new ProgramService(new ProgramRepository(db), cache);

        var created = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Web Development - Spring 2027",
            Courses = new List<CreateCourseItemRequest>
            {
                new() { Name = "HTML & CSS", Fee = 5000 },
                new() { Name = "React & TypeScript", Fee = 12000 }
            }
        });

        Assert.True(created.Success);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("Web Development - Spring 2027", created.Data.Name);
        Assert.Equal(2, created.Data.Courses.Count);
        Assert.Equal(5000, created.Data.Courses[0].Fee);
        Assert.Equal(12000, created.Data.Courses[1].Fee);
        Assert.Contains(CacheKeys.ProgramsAll, cache.RemovedKeys);
    }

    [Fact]
    public async Task CreateProgramAsync_RejectsEmptyCoursesDuplicateCourseNamesAndNegativeFees()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_RejectsEmptyCoursesDuplicateCourseNamesAndNegativeFees));
        var service = new ProgramService(new ProgramRepository(db), new InMemoryCacheService());

        var empty = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Empty Program",
            Courses = new List<CreateCourseItemRequest>()
        });
        Assert.False(empty.Success);
        Assert.Equal(400, empty.StatusCode);

        var dupCourse = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Dup Course Program",
            Courses = new List<CreateCourseItemRequest>
            {
                new() { Name = "C#", Fee = 5000 },
                new() { Name = "c#", Fee = 6000 }
            }
        });
        Assert.False(dupCourse.Success);
        Assert.Equal(400, dupCourse.StatusCode);

        var negativeFee = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Negative Fee Program",
            Courses = new List<CreateCourseItemRequest>
            {
                new() { Name = "C#", Fee = -100 }
            }
        });
        Assert.False(negativeFee.Success);
        Assert.Equal(400, negativeFee.StatusCode);
    }

    [Fact]
    public async Task CreateProgramAsync_Returns409OnDuplicateProgramName()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_Returns409OnDuplicateProgramName));
        var service = new ProgramService(new ProgramRepository(db), new InMemoryCacheService());

        await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Data Science",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "Python", Fee = 8000 } }
        });

        var dup = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "data science",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "ML", Fee = 10000 } }
        });
        Assert.False(dup.Success);
        Assert.Equal(409, dup.StatusCode);
    }

    [Fact]
    public async Task GetAllProgramsAsync_UsesReadThroughRedisCache()
    {
        await using var db = CreateInMemoryDb(nameof(GetAllProgramsAsync_UsesReadThroughRedisCache));
        var cache = new InMemoryCacheService();
        var service = new ProgramService(new ProgramRepository(db), cache);

        await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Bootcamp",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "Backend", Fee = 10000 } }
        });

        var firstFetch = await service.GetAllProgramsAsync();
        Assert.True(firstFetch.Success);
        Assert.Single(firstFetch.Data);
        Assert.Equal(1, cache.SetCount);

        db.Programs.Add(new backend.Models.Entities.Program { Name = "Uncached Program" });
        await db.SaveChangesAsync();

        var secondFetch = await service.GetAllProgramsAsync();
        Assert.True(secondFetch.Success);
        Assert.Single(secondFetch.Data);
        Assert.Equal(1, cache.SetCount);
    }

    [Fact]
    public async Task UpdateCourseFeeAsync_UpdatesCourseFeeWithoutModifyingStudentCourseSnapshots()
    {
        await using var db = CreateInMemoryDb(nameof(UpdateCourseFeeAsync_UpdatesCourseFeeWithoutModifyingStudentCourseSnapshots));
        var cache = new InMemoryCacheService();
        var service = new ProgramService(new ProgramRepository(db), cache);

        var program = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Fullstack",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "DotNet", Fee = 10000 } }
        });

        var courseId = program.Data.Courses[0].Id;

        var branch = new Branch { Code = "001", Name = "Dhaka" };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();

        var student = new Student
        {
            Name = "Test Student",
            Mobile = "01700000000",
            EnrolledBranchId = branch.Id,
            ProgramId = program.Data.Id,
            DiscountPercent = 0,
            TotalFee = 10000,
            TotalDiscount = 0,
            TotalPayable = 10000
        };
        db.Students.Add(student);
        await db.SaveChangesAsync();

        db.StudentCourses.Add(new StudentCourse
        {
            StudentId = student.Id,
            CourseId = courseId,
            CourseNameSnapshot = "DotNet",
            FeeSnapshot = 10000,
            DiscountAmount = 0,
            PayableAmount = 10000
        });
        await db.SaveChangesAsync();

        var updated = await service.UpdateCourseFeeAsync(courseId, new UpdateCourseFeeRequest { Fee = 15000 });

        Assert.True(updated.Success);
        Assert.Equal(200, updated.StatusCode);
        Assert.Equal(15000, updated.Data.Fee);
        Assert.Equal(2, cache.RemovedKeys.Count(k => k == CacheKeys.ProgramsAll));

        var snapshot = await db.StudentCourses.SingleAsync(sc => sc.CourseId == courseId);
        Assert.Equal(10000, snapshot.FeeSnapshot);
        Assert.Equal(10000, snapshot.PayableAmount);
    }

    [Fact]
    public async Task UpdateCourseFeeAsync_Returns404Or400()
    {
        await using var db = CreateInMemoryDb(nameof(UpdateCourseFeeAsync_Returns404Or400));
        var service = new ProgramService(new ProgramRepository(db), new InMemoryCacheService());

        var notFound = await service.UpdateCourseFeeAsync(999, new UpdateCourseFeeRequest { Fee = 5000 });
        Assert.False(notFound.Success);
        Assert.Equal(404, notFound.StatusCode);

        var negative = await service.UpdateCourseFeeAsync(1, new UpdateCourseFeeRequest { Fee = -1 });
        Assert.False(negative.Success);
        Assert.Equal(400, negative.StatusCode);

        var missing = await service.UpdateCourseFeeAsync(1, new UpdateCourseFeeRequest { Fee = null });
        Assert.False(missing.Success);
        Assert.Equal(400, missing.StatusCode);
    }

    [Fact]
    public async Task CreateProgramAsync_Validates200CharBoundariesForProgramAndCourses()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_Validates200CharBoundariesForProgramAndCourses));
        var service = new ProgramService(new ProgramRepository(db), new InMemoryCacheService());

        var ok200 = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = new string('P', 200),
            Courses = new List<CreateCourseItemRequest> { new() { Name = new string('C', 200), Fee = 1000 } }
        });
        Assert.True(ok200.Success);
        Assert.Equal(201, ok200.StatusCode);

        var badProg201 = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = new string('P', 201),
            Courses = new List<CreateCourseItemRequest> { new() { Name = "Valid Course", Fee = 1000 } }
        });
        Assert.False(badProg201.Success);
        Assert.Equal(400, badProg201.StatusCode);

        var badCourseEmpty = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Medical Batch 2027",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "  ", Fee = 1000 } }
        });
        Assert.False(badCourseEmpty.Success);
        Assert.Equal(400, badCourseEmpty.StatusCode);

        var badCourse201 = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Medical Batch 2027",
            Courses = new List<CreateCourseItemRequest> { new() { Name = new string('C', 201), Fee = 1000 } }
        });
        Assert.False(badCourse201.Success);
        Assert.Equal(400, badCourse201.StatusCode);
        Assert.DoesNotContain(db.Programs, p => p.Name == "Medical Batch 2027");
    }
}
