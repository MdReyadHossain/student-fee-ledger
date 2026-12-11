using backend_asp_template.Models;
using backend_asp_template.Models.Entities;
using Microsoft.EntityFrameworkCore;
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

        Assert.Equal("branches", model.FindEntityType(typeof(Branch))?.GetTableName());
        Assert.Equal("branch_receipt_counters", model.FindEntityType(typeof(BranchReceiptCounter))?.GetTableName());
        Assert.Equal("programs", model.FindEntityType(typeof(backend_asp_template.Models.Entities.Program))?.GetTableName());
        Assert.Equal("courses", model.FindEntityType(typeof(Course))?.GetTableName());
        Assert.Equal("students", model.FindEntityType(typeof(Student))?.GetTableName());
        Assert.Equal("student_courses", model.FindEntityType(typeof(StudentCourse))?.GetTableName());
        Assert.Equal("payments", model.FindEntityType(typeof(Payment))?.GetTableName());
        Assert.Equal("payment_reversals", model.FindEntityType(typeof(PaymentReversal))?.GetTableName());
    }

    [Fact]
    public void Model_EnforcesDeleteBehaviorRestrictOnAllLedgerForeignKeys()
    {
        using var context = CreateContext();
        var ledgerEntityTypes = new[]
        {
            typeof(Branch),
            typeof(BranchReceiptCounter),
            typeof(backend_asp_template.Models.Entities.Program),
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
}
