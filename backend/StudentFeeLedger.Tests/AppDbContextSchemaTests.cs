using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using backend.Models;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace StudentFeeLedger.Tests;

public class AppDbContextSchemaTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=student_fee_ledger;Username=postgres;Password=postgres")
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void Model_ContainsAllEightLedgerTablesWithExpectedNames()
    {
        using var context = CreateContext();
        var model = context.Model;

        Assert.Equal("Branches", model.FindEntityType(typeof(Branch))?.GetTableName());
        Assert.Equal("BranchReceiptCounters", model.FindEntityType(typeof(BranchReceiptCounter))?.GetTableName());
        Assert.Equal("Programs", model.FindEntityType(typeof(backend.Models.Entities.Program))?.GetTableName());
        Assert.Equal("Courses", model.FindEntityType(typeof(Course))?.GetTableName());
        Assert.Equal("Students", model.FindEntityType(typeof(Student))?.GetTableName());
        Assert.Equal("StudentCourses", model.FindEntityType(typeof(StudentCourse))?.GetTableName());
        Assert.Equal("Payments", model.FindEntityType(typeof(Payment))?.GetTableName());
        Assert.Equal("PaymentReversals", model.FindEntityType(typeof(PaymentReversal))?.GetTableName());
    }

    [Fact]
    public void Model_EnforcesDeleteBehaviorRestrictOnAllLedgerForeignKeys()
    {
        using var context = CreateContext();
        var ledgerEntityTypes = new[]
        {
            typeof(Branch),
            typeof(BranchReceiptCounter),
            typeof(backend.Models.Entities.Program),
            typeof(Course),
            typeof(Student),
            typeof(StudentCourse),
            typeof(Payment),
            typeof(PaymentReversal)
        };

        foreach (var clrType in ledgerEntityTypes)
        {
            var entityType = context.Model.FindEntityType(clrType)!;
            foreach (var fk in entityType.GetForeignKeys())
            {
                Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior);
            }
        }
    }

    [Fact]
    public void Model_ConfiguresRequiredUniqueIndexes()
    {
        using var context = CreateContext();

        var branchEntity = context.Model.FindEntityType(typeof(Branch))!;
        Assert.Contains(branchEntity.GetIndexes(), i => i.IsUnique && i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(Branch.Code) }));
        Assert.Contains(branchEntity.GetIndexes(), i => i.IsUnique && i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(Branch.Name) }));

        var studentEntity = context.Model.FindEntityType(typeof(Student))!;
        Assert.Contains(studentEntity.GetIndexes(), i => i.IsUnique && i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(Student.Mobile), nameof(Student.ProgramId) }));

        var paymentEntity = context.Model.FindEntityType(typeof(Payment))!;
        Assert.Contains(paymentEntity.GetIndexes(), i => i.IsUnique && i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(Payment.ReceiptNumber) }));

        var reversalEntity = context.Model.FindEntityType(typeof(PaymentReversal))!;
        Assert.Contains(reversalEntity.GetIndexes(), i => i.IsUnique && i.Properties.Select(p => p.Name).SequenceEqual(new[] { nameof(PaymentReversal.PaymentId) }));
    }

    [Fact]
    public void Model_ConfiguresExpectedCheckConstraints()
    {
        using var context = CreateContext();
        var designTimeModel = context.GetService<IDesignTimeModel>().Model;

        var branchChecks = designTimeModel.FindEntityType(typeof(Branch))!.GetCheckConstraints().Select(c => c.Name).ToList();
        Assert.Contains("CK_branches_code_format", branchChecks);

        var counterChecks = designTimeModel.FindEntityType(typeof(BranchReceiptCounter))!.GetCheckConstraints().Select(c => c.Name).ToList();
        Assert.Contains("CK_branch_receipt_counters_last_sequence", counterChecks);

        var paymentChecks = designTimeModel.FindEntityType(typeof(Payment))!.GetCheckConstraints().Select(c => c.Name).ToList();
        Assert.Contains("CK_payments_receipt_number_format", paymentChecks);
        Assert.Contains("CK_payments_amount", paymentChecks);

        var reversalChecks = designTimeModel.FindEntityType(typeof(PaymentReversal))!.GetCheckConstraints().Select(c => c.Name).ToList();
        Assert.Contains("CK_payment_reversals_reason_non_empty", reversalChecks);
    }

    [Fact]
    public void Entities_AllHaveKeyCreatedAtUpdatedAtAndForeignKeyDataAnnotations()
    {
        var ledgerEntityTypes = new[]
        {
            typeof(Branch),
            typeof(BranchReceiptCounter),
            typeof(backend.Models.Entities.Program),
            typeof(Course),
            typeof(Student),
            typeof(StudentCourse),
            typeof(Payment),
            typeof(PaymentReversal)
        };

        foreach (var type in ledgerEntityTypes)
        {
            Assert.Contains(type.GetProperties(), p => p.GetCustomAttribute<KeyAttribute>() is not null);
            Assert.NotNull(type.GetProperty("CreatedAt"));
            Assert.NotNull(type.GetProperty("UpdatedAt"));
        }

        Assert.NotNull(typeof(BranchReceiptCounter).GetProperty(nameof(BranchReceiptCounter.BranchId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(Course).GetProperty(nameof(Course.ProgramId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(Student).GetProperty(nameof(Student.EnrolledBranchId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(Student).GetProperty(nameof(Student.ProgramId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(StudentCourse).GetProperty(nameof(StudentCourse.StudentId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(StudentCourse).GetProperty(nameof(StudentCourse.CourseId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(Payment).GetProperty(nameof(Payment.StudentId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(Payment).GetProperty(nameof(Payment.BranchId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(PaymentReversal).GetProperty(nameof(PaymentReversal.PaymentId))?.GetCustomAttribute<ForeignKeyAttribute>());
        Assert.NotNull(typeof(PaymentReversal).GetProperty(nameof(PaymentReversal.BranchId))?.GetCustomAttribute<ForeignKeyAttribute>());
    }

    [Fact]
    public async Task SaveChangesAsync_AutomaticallySetsAndUpdatesCreatedAtAndUpdatedAt()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nameof(SaveChangesAsync_AutomaticallySetsAndUpdatesCreatedAtAndUpdatedAt))
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var context = new AppDbContext(options);

        var branch = new Branch
        {
            Code = "001",
            Name = "Main Branch",
            CreatedAt = default,
            UpdatedAt = default
        };

        context.Branches.Add(branch);
        await context.SaveChangesAsync();

        var originalCreatedAt = branch.CreatedAt;
        var originalUpdatedAt = branch.UpdatedAt;

        Assert.NotEqual(default, originalCreatedAt);
        Assert.NotEqual(default, originalUpdatedAt);

        await Task.Delay(20);
        branch.Name = "Main Branch Updated";
        branch.CreatedAt = originalCreatedAt.AddYears(-5); // attempt tampering should be ignored on modify

        await context.SaveChangesAsync();

        Assert.Equal(originalCreatedAt, branch.CreatedAt);
        Assert.True(branch.UpdatedAt > originalUpdatedAt);
    }
}
