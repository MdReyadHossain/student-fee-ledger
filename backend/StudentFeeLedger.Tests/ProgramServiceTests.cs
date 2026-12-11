using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Exceptions;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;
using backend_asp_template.Services;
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
        var service = new ProgramService(db, cache);

        var created = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Web Development - Spring 2027",
            Courses = new List<CreateCourseItemRequest>
            {
                new() { Name = "HTML & CSS", Fee = 5000 },
                new() { Name = "React & TypeScript", Fee = 12000 }
            }
        });

        Assert.Equal("Web Development - Spring 2027", created.Name);
        Assert.Equal(2, created.Courses.Count);
        Assert.Equal(5000, created.Courses[0].Fee);
        Assert.Equal(12000, created.Courses[1].Fee);
        Assert.Contains(CacheKeys.ProgramsAll, cache.RemovedKeys);
    }

    [Fact]
    public async Task CreateProgramAsync_RejectsEmptyCoursesDuplicateCourseNamesAndNegativeFees()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_RejectsEmptyCoursesDuplicateCourseNamesAndNegativeFees));
        var service = new ProgramService(db, new InMemoryCacheService());

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateProgramAsync(new CreateProgramRequest
            {
                Name = "Empty Program",
                Courses = new List<CreateCourseItemRequest>()
            }));

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateProgramAsync(new CreateProgramRequest
            {
                Name = "Dup Course Program",
                Courses = new List<CreateCourseItemRequest>
                {
                    new() { Name = "C#", Fee = 5000 },
                    new() { Name = "c#", Fee = 6000 }
                }
            }));

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.CreateProgramAsync(new CreateProgramRequest
            {
                Name = "Negative Fee Program",
                Courses = new List<CreateCourseItemRequest>
                {
                    new() { Name = "C#", Fee = -100 }
                }
            }));
    }

    [Fact]
    public async Task CreateProgramAsync_ThrowsConflictOnDuplicateProgramName()
    {
        await using var db = CreateInMemoryDb(nameof(CreateProgramAsync_ThrowsConflictOnDuplicateProgramName));
        var service = new ProgramService(db, new InMemoryCacheService());

        await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Data Science",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "Python", Fee = 8000 } }
        });

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateProgramAsync(new CreateProgramRequest
            {
                Name = "data science",
                Courses = new List<CreateCourseItemRequest> { new() { Name = "ML", Fee = 10000 } }
            }));
    }

    [Fact]
    public async Task GetAllProgramsAsync_UsesReadThroughRedisCache()
    {
        await using var db = CreateInMemoryDb(nameof(GetAllProgramsAsync_UsesReadThroughRedisCache));
        var cache = new InMemoryCacheService();
        var service = new ProgramService(db, cache);

        await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Bootcamp",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "Backend", Fee = 10000 } }
        });

        var firstFetch = await service.GetAllProgramsAsync();
        Assert.Single(firstFetch);
        Assert.Equal(1, cache.SetCount);

        db.Programs.Add(new backend_asp_template.Models.Entities.Program { Name = "Uncached Program" });
        await db.SaveChangesAsync();

        var secondFetch = await service.GetAllProgramsAsync();
        Assert.Single(secondFetch);
        Assert.Equal(1, cache.SetCount);
    }

    [Fact]
    public async Task UpdateCourseFeeAsync_UpdatesCourseFeeWithoutModifyingStudentCourseSnapshots()
    {
        await using var db = CreateInMemoryDb(nameof(UpdateCourseFeeAsync_UpdatesCourseFeeWithoutModifyingStudentCourseSnapshots));
        var cache = new InMemoryCacheService();
        var service = new ProgramService(db, cache);

        var program = await service.CreateProgramAsync(new CreateProgramRequest
        {
            Name = "Fullstack",
            Courses = new List<CreateCourseItemRequest> { new() { Name = "DotNet", Fee = 10000 } }
        });

        var courseId = program.Courses[0].Id;

        var branch = new Branch { Code = "001", Name = "Dhaka" };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();

        var student = new Student
        {
            Name = "Test Student",
            Mobile = "01700000000",
            EnrolledBranchId = branch.Id,
            ProgramId = program.Id,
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

        Assert.Equal(15000, updated.Fee);
        Assert.Equal(2, cache.RemovedKeys.Count(k => k == CacheKeys.ProgramsAll));

        var snapshot = await db.StudentCourses.SingleAsync(sc => sc.CourseId == courseId);
        Assert.Equal(10000, snapshot.FeeSnapshot);
        Assert.Equal(10000, snapshot.PayableAmount);
    }

    [Fact]
    public async Task UpdateCourseFeeAsync_ThrowsNotFoundOrBadRequest()
    {
        await using var db = CreateInMemoryDb(nameof(UpdateCourseFeeAsync_ThrowsNotFoundOrBadRequest));
        var service = new ProgramService(db, new InMemoryCacheService());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateCourseFeeAsync(999, new UpdateCourseFeeRequest { Fee = 5000 }));

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.UpdateCourseFeeAsync(1, new UpdateCourseFeeRequest { Fee = -1 }));

        await Assert.ThrowsAsync<BadRequestException>(() =>
            service.UpdateCourseFeeAsync(1, new UpdateCourseFeeRequest { Fee = null }));
    }
}
