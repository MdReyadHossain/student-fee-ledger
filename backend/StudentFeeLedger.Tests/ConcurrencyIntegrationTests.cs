using System.Text.RegularExpressions;
using backend.Helpers.Configuration;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using backend.Repositories;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace StudentFeeLedger.Tests;

[CollectionDefinition("PostgresConcurrency", DisableParallelization = true)]
public class PostgresConcurrencyCollection : ICollectionFixture<object> { }

[Collection("PostgresConcurrency")]
public class ConcurrencyIntegrationTests
{
    private static readonly Regex TenDigitRegex = new(@"^[0-9]{10}$", RegexOptions.Compiled);

    private static string ResolveTestConnectionString()
    {
        var envConnection = Environment.GetEnvironmentVariable("TEST_POSTGRES_CONNECTION");
        string raw;

        if (!string.IsNullOrWhiteSpace(envConnection))
        {
            raw = envConnection;
        }
        else
        {
            var envPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env"));
            if (File.Exists(envPath))
            {
                DotNetEnv.Env.Load(envPath);
            }

            var config = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();
            raw = ConfigurationHelper.ResolvePostgresConnectionString(config);
        }

        // Keep pool size within managed PostgreSQL connection limits while executing 60-120 concurrent tasks
        var builder = new NpgsqlConnectionStringBuilder(raw)
        {
            MaxPoolSize = 15,
            Timeout = 30,
            CommandTimeout = 30
        };
        return builder.ConnectionString;
    }

    private static AppDbContext CreatePgDb(string connectionString)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<string> PickUnusedBranchCodeAsync(AppDbContext db, int startFrom)
    {
        var existing = await db.Branches.AsNoTracking().Select(b => b.Code).ToListAsync();
        var set = existing.ToHashSet();
        for (var codeNum = startFrom; codeNum >= 800; codeNum--)
        {
            var code = codeNum.ToString("D3");
            if (!set.Contains(code))
            {
                return code;
            }
        }
        throw new InvalidOperationException("No free test branch code in 800-999 range.");
    }

    private static async Task CleanupTestGraphAsync(
        string connectionString,
        List<long> studentIds,
        List<long> branchIds,
        List<long> programIds)
    {
        await using var db = CreatePgDb(connectionString);

        if (studentIds.Count > 0)
        {
            var paymentIds = await db.Payments
                .Where(p => studentIds.Contains(p.StudentId))
                .Select(p => p.Id)
                .ToListAsync();

            if (paymentIds.Count > 0)
            {
                await db.PaymentReversals.Where(r => paymentIds.Contains(r.PaymentId)).ExecuteDeleteAsync();
                await db.Payments.Where(p => paymentIds.Contains(p.Id)).ExecuteDeleteAsync();
            }

            await db.StudentCourses.Where(sc => studentIds.Contains(sc.StudentId)).ExecuteDeleteAsync();
            await db.Students.Where(s => studentIds.Contains(s.Id)).ExecuteDeleteAsync();
        }

        if (programIds.Count > 0)
        {
            await db.Courses.Where(c => programIds.Contains(c.ProgramId)).ExecuteDeleteAsync();
            await db.Programs.Where(p => programIds.Contains(p.Id)).ExecuteDeleteAsync();
        }

        if (branchIds.Count > 0)
        {
            await db.BranchReceiptCounters.Where(c => branchIds.Contains(c.BranchId)).ExecuteDeleteAsync();
            await db.Branches.Where(b => branchIds.Contains(b.Id)).ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task FiftyPlusConcurrentPaymentsOnSameStudent_NeverCauseOverpayment()
    {
        var conn = ResolveTestConnectionString();
        var createdStudents = new List<long>();
        var createdBranches = new List<long>();
        var createdPrograms = new List<long>();

        try
        {
            long branchId;
            long studentId;

            await using (var setupDb = CreatePgDb(conn))
            {
                var code = await PickUnusedBranchCodeAsync(setupDb, 990);
                var branchSvc = new BranchService(new BranchRepository(setupDb), new InMemoryCacheService());
                var branchRes = await branchSvc.CreateBranchAsync(new CreateBranchRequest
                {
                    Name = $"ConcurrencyBranch_{Guid.NewGuid():N}",
                    Code = code
                });
                Assert.True(branchRes.Success, branchRes.Message);
                branchId = branchRes.Data.Id;
                createdBranches.Add(branchId);

                var progSvc = new ProgramService(new ProgramRepository(setupDb), new InMemoryCacheService());
                var progRes = await progSvc.CreateProgramAsync(new CreateProgramRequest
                {
                    Name = $"ConcurrencyProg_{Guid.NewGuid():N}",
                    Courses = new List<CreateCourseItemRequest> { new() { Name = "Core", Fee = 10000 } }
                });
                Assert.True(progRes.Success, progRes.Message);
                createdPrograms.Add(progRes.Data.Id);

                var studSvc = new StudentService(
                    new StudentRepository(setupDb),
                    new BranchRepository(setupDb),
                    new ProgramRepository(setupDb));
                var studRes = await studSvc.EnrollStudentAsync(new EnrollStudentRequest
                {
                    Name = "Concurrent Payer",
                    Mobile = $"017{Random.Shared.Next(10000000, 99999999)}",
                    BranchId = branchId,
                    ProgramId = progRes.Data.Id,
                    CourseIds = new List<long> { progRes.Data.Courses[0].Id },
                    DiscountPercent = 0m
                });
                Assert.True(studRes.Success, studRes.Message);
                studentId = studRes.Data.Id;
                createdStudents.Add(studentId);
            }

            // 60 concurrent payments of 500 BDT against 10,000 BDT payable => exactly 20 must succeed, 40 must fail with 422
            const int concurrentRequests = 60;
            var idemp = new InMemoryIdempotencyService();

            var tasks = Enumerable.Range(0, concurrentRequests).Select(async i =>
            {
                await using var db = CreatePgDb(conn);
                var paymentSvc = new PaymentService(new PaymentRepository(db), idemp);
                return await paymentSvc.CollectPaymentAsync(
                    studentId,
                    new CollectPaymentRequest { BranchId = branchId, Amount = 500 },
                    $"conc-pay-{Guid.NewGuid():N}-{i}");
            });

            var results = await Task.WhenAll(tasks);

            var succeeded = results.Where(r => r.Success).ToList();
            var rejected422 = results.Where(r => !r.Success && r.StatusCode == 422).ToList();

            Assert.Equal(20, succeeded.Count);
            Assert.Equal(40, rejected422.Count);

            await using var verifyDb = CreatePgDb(conn);
            var verifyStudentSvc = new StudentService(
                new StudentRepository(verifyDb),
                new BranchRepository(verifyDb),
                new ProgramRepository(verifyDb));
            var detail = await verifyStudentSvc.GetStudentByIdAsync(studentId);
            Assert.Equal(10000, detail.Data.TotalPaid);
            Assert.Equal(0, detail.Data.Due);
        }
        finally
        {
            await CleanupTestGraphAsync(conn, createdStudents, createdBranches, createdPrograms);
        }
    }

    [Fact]
    public async Task HundredPlusConcurrentPayments_ProduceStrictlyGaplessUnique10DigitReceipts()
    {
        var conn = ResolveTestConnectionString();
        var createdStudents = new List<long>();
        var createdBranches = new List<long>();
        var createdPrograms = new List<long>();

        try
        {
            long branchId;
            string branchCode;
            long student1Id;
            long student2Id;

            await using (var setupDb = CreatePgDb(conn))
            {
                branchCode = await PickUnusedBranchCodeAsync(setupDb, 980);
                var branchSvc = new BranchService(new BranchRepository(setupDb), new InMemoryCacheService());
                var branchRes = await branchSvc.CreateBranchAsync(new CreateBranchRequest
                {
                    Name = $"GaplessBranch_{Guid.NewGuid():N}",
                    Code = branchCode
                });
                Assert.True(branchRes.Success, branchRes.Message);
                branchId = branchRes.Data.Id;
                createdBranches.Add(branchId);

                var progSvc = new ProgramService(new ProgramRepository(setupDb), new InMemoryCacheService());
                var progRes = await progSvc.CreateProgramAsync(new CreateProgramRequest
                {
                    Name = $"GaplessProg_{Guid.NewGuid():N}",
                    Courses = new List<CreateCourseItemRequest>
                    {
                        new() { Name = "Module 1", Fee = 15000 },
                        new() { Name = "Module 2", Fee = 5000 }
                    }
                });
                Assert.True(progRes.Success, progRes.Message);
                createdPrograms.Add(progRes.Data.Id);

                var studSvc = new StudentService(
                    new StudentRepository(setupDb),
                    new BranchRepository(setupDb),
                    new ProgramRepository(setupDb));

                var s1 = await studSvc.EnrollStudentAsync(new EnrollStudentRequest
                {
                    Name = "Gapless Student 1",
                    Mobile = $"018{Random.Shared.Next(10000000, 99999999)}",
                    BranchId = branchId,
                    ProgramId = progRes.Data.Id,
                    CourseIds = new List<long> { progRes.Data.Courses[0].Id }, // 15,000 payable
                    DiscountPercent = 0m
                });
                var s2 = await studSvc.EnrollStudentAsync(new EnrollStudentRequest
                {
                    Name = "Gapless Student 2",
                    Mobile = $"019{Random.Shared.Next(10000000, 99999999)}",
                    BranchId = branchId,
                    ProgramId = progRes.Data.Id,
                    CourseIds = new List<long> { progRes.Data.Courses[1].Id }, // 5,000 payable
                    DiscountPercent = 0m
                });

                student1Id = s1.Data.Id;
                student2Id = s2.Data.Id;
                createdStudents.Add(student1Id);
                createdStudents.Add(student2Id);
            }

            // 120 concurrent payments (60 of 500 on s1 -> 30 succeed; 60 of 500 on s2 -> 10 succeed => 40 succeed, 80 fail with 422)
            var idemp = new InMemoryIdempotencyService();
            var tasks = Enumerable.Range(0, 120).Select(async i =>
            {
                var targetStudentId = i % 2 == 0 ? student1Id : student2Id;
                await using var db = CreatePgDb(conn);
                var paymentSvc = new PaymentService(new PaymentRepository(db), idemp);
                return await paymentSvc.CollectPaymentAsync(
                    targetStudentId,
                    new CollectPaymentRequest { BranchId = branchId, Amount = 500 },
                    $"gapless-pay-{Guid.NewGuid():N}-{i}");
            });

            var results = await Task.WhenAll(tasks);

            var succeeded = results.Where(r => r.Success).ToList();
            var failed422 = results.Where(r => !r.Success && r.StatusCode == 422).ToList();

            Assert.Equal(40, succeeded.Count);
            Assert.Equal(80, failed422.Count);

            var receipts = succeeded.Select(r => r.Data.ReceiptNumber).OrderBy(r => r).ToList();
            Assert.All(receipts, r => Assert.Matches(TenDigitRegex, r));
            Assert.Equal(40, receipts.Distinct().Count());

            var expectedReceipts = Enumerable.Range(1, 40)
                .Select(seq => $"{branchCode}{seq:D7}")
                .ToList();
            Assert.Equal(expectedReceipts, receipts);

            await using var verifyDb = CreatePgDb(conn);
            var counter = await verifyDb.BranchReceiptCounters.SingleAsync(c => c.BranchId == branchId);
            Assert.Equal(40L, counter.LastSequence);
        }
        finally
        {
            await CleanupTestGraphAsync(conn, createdStudents, createdBranches, createdPrograms);
        }
    }

    [Fact]
    public async Task ConcurrentReversalsOnSamePayment_SucceedExactlyOnce()
    {
        var conn = ResolveTestConnectionString();
        var createdStudents = new List<long>();
        var createdBranches = new List<long>();
        var createdPrograms = new List<long>();

        try
        {
            long branchId;
            long studentId;
            long paymentId;

            await using (var setupDb = CreatePgDb(conn))
            {
                var code = await PickUnusedBranchCodeAsync(setupDb, 970);
                var branchSvc = new BranchService(new BranchRepository(setupDb), new InMemoryCacheService());
                var branchRes = await branchSvc.CreateBranchAsync(new CreateBranchRequest
                {
                    Name = $"ReversalBranch_{Guid.NewGuid():N}",
                    Code = code
                });
                branchId = branchRes.Data.Id;
                createdBranches.Add(branchId);

                var progSvc = new ProgramService(new ProgramRepository(setupDb), new InMemoryCacheService());
                var progRes = await progSvc.CreateProgramAsync(new CreateProgramRequest
                {
                    Name = $"ReversalProg_{Guid.NewGuid():N}",
                    Courses = new List<CreateCourseItemRequest> { new() { Name = "Course", Fee = 5000 } }
                });
                createdPrograms.Add(progRes.Data.Id);

                var studSvc = new StudentService(
                    new StudentRepository(setupDb),
                    new BranchRepository(setupDb),
                    new ProgramRepository(setupDb));
                var s1 = await studSvc.EnrollStudentAsync(new EnrollStudentRequest
                {
                    Name = "Reversal Student",
                    Mobile = $"016{Random.Shared.Next(10000000, 99999999)}",
                    BranchId = branchId,
                    ProgramId = progRes.Data.Id,
                    CourseIds = new List<long> { progRes.Data.Courses[0].Id },
                    DiscountPercent = 0m
                });
                studentId = s1.Data.Id;
                createdStudents.Add(studentId);

                var paySvc = new PaymentService(new PaymentRepository(setupDb), new InMemoryIdempotencyService());
                var paid = await paySvc.CollectPaymentAsync(
                    studentId,
                    new CollectPaymentRequest { BranchId = branchId, Amount = 2000 },
                    $"rev-setup-{Guid.NewGuid():N}");
                Assert.True(paid.Success, paid.Message);
                paymentId = paid.Data.Id;
            }

            // Fire 30 concurrent reversal requests for the same paymentId
            var idemp = new InMemoryIdempotencyService();
            var tasks = Enumerable.Range(0, 30).Select(async i =>
            {
                await using var db = CreatePgDb(conn);
                var paySvc = new PaymentService(new PaymentRepository(db), idemp);
                return await paySvc.ReversePaymentAsync(
                    paymentId,
                    new ReversePaymentRequest { Reason = $"Concurrent reversal #{i}" },
                    $"conc-rev-{Guid.NewGuid():N}-{i}");
            });

            var results = await Task.WhenAll(tasks);

            var succeeded = results.Where(r => r.Success).ToList();
            var conflicts = results.Where(r => !r.Success && r.StatusCode == 409).ToList();

            Assert.Single(succeeded);
            Assert.Equal(29, conflicts.Count);

            await using var verifyDb = CreatePgDb(conn);
            var reversalCount = await verifyDb.PaymentReversals.CountAsync(r => r.PaymentId == paymentId);
            Assert.Equal(1, reversalCount);

            var verifyStudentSvc = new StudentService(
                new StudentRepository(verifyDb),
                new BranchRepository(verifyDb),
                new ProgramRepository(verifyDb));
            var detail = await verifyStudentSvc.GetStudentByIdAsync(studentId);
            Assert.Equal(0, detail.Data.TotalPaid);
            Assert.Equal(5000, detail.Data.Due);
        }
        finally
        {
            await CleanupTestGraphAsync(conn, createdStudents, createdBranches, createdPrograms);
        }
    }

    [Fact]
    public async Task CourseFeeChange_DoesNotAlterExistingStudentDueInPostgres()
    {
        var conn = ResolveTestConnectionString();
        var createdStudents = new List<long>();
        var createdBranches = new List<long>();
        var createdPrograms = new List<long>();

        try
        {
            await using var db = CreatePgDb(conn);
            var code = await PickUnusedBranchCodeAsync(db, 960);

            var branchSvc = new BranchService(new BranchRepository(db), new InMemoryCacheService());
            var branch = (await branchSvc.CreateBranchAsync(new CreateBranchRequest
            {
                Name = $"SnapshotBranch_{Guid.NewGuid():N}",
                Code = code
            })).Data;
            createdBranches.Add(branch.Id);

            var progSvc = new ProgramService(new ProgramRepository(db), new InMemoryCacheService());
            var prog = (await progSvc.CreateProgramAsync(new CreateProgramRequest
            {
                Name = $"SnapshotProg_{Guid.NewGuid():N}",
                Courses = new List<CreateCourseItemRequest> { new() { Name = "DotNet", Fee = 10000 } }
            })).Data;
            createdPrograms.Add(prog.Id);

            var studSvc = new StudentService(
                new StudentRepository(db),
                new BranchRepository(db),
                new ProgramRepository(db));
            var s1 = (await studSvc.EnrollStudentAsync(new EnrollStudentRequest
            {
                Name = "Existing Student",
                Mobile = $"015{Random.Shared.Next(10000000, 99999999)}",
                BranchId = branch.Id,
                ProgramId = prog.Id,
                CourseIds = new List<long> { prog.Courses[0].Id },
                DiscountPercent = 10m
            })).Data;
            createdStudents.Add(s1.Id);

            var paySvc = new PaymentService(new PaymentRepository(db), new InMemoryIdempotencyService());
            await paySvc.CollectPaymentAsync(s1.Id, new CollectPaymentRequest { BranchId = branch.Id, Amount = 3000 }, $"snap-{Guid.NewGuid():N}");

            // Admin increases fee from 10,000 to 15,000
            var feeUpdate = await progSvc.UpdateCourseFeeAsync(prog.Courses[0].Id, new UpdateCourseFeeRequest { Fee = 15000 });
            Assert.True(feeUpdate.Success);

            // New student gets new fee (15,000 - 10% = 13,500)
            var s2 = (await studSvc.EnrollStudentAsync(new EnrollStudentRequest
            {
                Name = "Future Student",
                Mobile = $"014{Random.Shared.Next(10000000, 99999999)}",
                BranchId = branch.Id,
                ProgramId = prog.Id,
                CourseIds = new List<long> { prog.Courses[0].Id },
                DiscountPercent = 10m
            })).Data;
            createdStudents.Add(s2.Id);

            var existingDetail = await studSvc.GetStudentByIdAsync(s1.Id);
            Assert.Equal(10000, existingDetail.Data.TotalFee);
            Assert.Equal(9000, existingDetail.Data.TotalPayable);
            Assert.Equal(3000, existingDetail.Data.TotalPaid);
            Assert.Equal(6000, existingDetail.Data.Due);

            Assert.Equal(15000, s2.TotalFee);
            Assert.Equal(13500, s2.TotalPayable);
            Assert.Equal(13500, s2.Due);
        }
        finally
        {
            await CleanupTestGraphAsync(conn, createdStudents, createdBranches, createdPrograms);
        }
    }

    [Fact]
    public async Task MixedConcurrentPaymentsAndReversalsOnSameStudent_AreDeadlockFreeAndConsistent()
    {
        var conn = ResolveTestConnectionString();
        var createdStudents = new List<long>();
        var createdBranches = new List<long>();
        var createdPrograms = new List<long>();

        try
        {
            await using var setupDb = CreatePgDb(conn);
            var code = await PickUnusedBranchCodeAsync(setupDb, 950);

            var branchSvc = new BranchService(new BranchRepository(setupDb), new InMemoryCacheService());
            var branch = (await branchSvc.CreateBranchAsync(new CreateBranchRequest
            {
                Name = $"MixedLockBranch_{Guid.NewGuid():N}",
                Code = code
            })).Data;
            createdBranches.Add(branch.Id);

            var progSvc = new ProgramService(new ProgramRepository(setupDb), new InMemoryCacheService());
            var prog = (await progSvc.CreateProgramAsync(new CreateProgramRequest
            {
                Name = $"MixedLockProg_{Guid.NewGuid():N}",
                Courses = new List<CreateCourseItemRequest> { new() { Name = "Systems", Fee = 20000 } }
            })).Data;
            createdPrograms.Add(prog.Id);

            var studSvc = new StudentService(
                new StudentRepository(setupDb),
                new BranchRepository(setupDb),
                new ProgramRepository(setupDb));
            var student = (await studSvc.EnrollStudentAsync(new EnrollStudentRequest
            {
                Name = "Mixed Concurrency Student",
                Mobile = $"013{Random.Shared.Next(10000000, 99999999)}",
                BranchId = branch.Id,
                ProgramId = prog.Id,
                CourseIds = new List<long> { prog.Courses[0].Id },
                DiscountPercent = 0m
            })).Data;
            createdStudents.Add(student.Id);

            var seededPaymentIds = new List<long>();
            var seedPaySvc = new PaymentService(new PaymentRepository(setupDb), new InMemoryIdempotencyService());
            for (var i = 0; i < 6; i++)
            {
                var res = await seedPaySvc.CollectPaymentAsync(
                    student.Id,
                    new CollectPaymentRequest { BranchId = branch.Id, Amount = 1000 },
                    $"mixed-seed-{i}-{Guid.NewGuid():N}");
                Assert.True(res.Success);
                seededPaymentIds.Add(res.Data.Id);
            }

            // Concurrently issue 15 new payments AND 6 reversals (with duplicates) targeting the exact same student row lock
            var idemp = new InMemoryIdempotencyService();
            var paymentTasks = Enumerable.Range(0, 15).Select(i => Task.Run(async () =>
            {
                await using var db = CreatePgDb(conn);
                var svc = new PaymentService(new PaymentRepository(db), idemp);
                return await svc.CollectPaymentAsync(
                    student.Id,
                    new CollectPaymentRequest { BranchId = branch.Id, Amount = 1000 },
                    $"mixed-pay-{i}-{Guid.NewGuid():N}");
            }));

            var reversalTasks = seededPaymentIds.SelectMany(pid => Enumerable.Range(0, 2).Select(attempt => Task.Run(async () =>
            {
                await using var db = CreatePgDb(conn);
                var svc = new PaymentService(new PaymentRepository(db), idemp);
                return await svc.ReversePaymentAsync(
                    pid,
                    new ReversePaymentRequest { Reason = $"Mixed lock reversal #{attempt}" },
                    $"mixed-rev-{pid}-{attempt}-{Guid.NewGuid():N}");
            })));

            var payResults = await Task.WhenAll(paymentTasks);
            var revResults = await Task.WhenAll(reversalTasks);

            // Zero unhandled exceptions / deadlocks: every call returned an explicit business outcome
            Assert.All(payResults, r => Assert.True(r.StatusCode is 201 or 422));
            Assert.Equal(6, revResults.Count(r => r.StatusCode == 201));
            Assert.Equal(6, revResults.Count(r => r.StatusCode == 409));

            await using var verifyDb = CreatePgDb(conn);
            var detailSvc = new StudentService(new StudentRepository(verifyDb), new BranchRepository(verifyDb), new ProgramRepository(verifyDb));
            var finalDetail = await detailSvc.GetStudentByIdAsync(student.Id);
            var expectedPaid = finalDetail.Data.Payments.Where(p => !p.IsReversed).Sum(p => p.Amount);
            Assert.Equal(expectedPaid, finalDetail.Data.TotalPaid);
            Assert.Equal(20000 - expectedPaid, finalDetail.Data.Due);
            Assert.True(finalDetail.Data.Due >= 0);
        }
        finally
        {
            await CleanupTestGraphAsync(conn, createdStudents, createdBranches, createdPrograms);
        }
    }
}
