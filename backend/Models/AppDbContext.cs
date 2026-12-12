using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Login> Logins { get; set; } = null!;
        public DbSet<VerificationEmail> VerificationEmails { get; set; } = null!;

        // Student Fee & Due Ledger Entities
        public DbSet<Branch> Branches { get; set; } = null!;
        public DbSet<BranchReceiptCounter> BranchReceiptCounters { get; set; } = null!;
        public DbSet<Entities.Program> Programs { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<StudentCourse> StudentCourses { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<PaymentReversal> PaymentReversals { get; set; } = null!;

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditTimestamps();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditTimestamps();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ApplyRestrictDeleteBehavior(modelBuilder);
            ApplyDefaultAuditTimestamps(modelBuilder);
            ApplyCheckConstraints(modelBuilder);
        }

        private void ApplyAuditTimestamps()
        {
            var utcNow = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State != EntityState.Added && entry.State != EntityState.Modified)
                {
                    continue;
                }

                var createdAtProp = entry.Metadata.FindProperty("CreatedAt");
                var updatedAtProp = entry.Metadata.FindProperty("UpdatedAt");

                if (entry.State == EntityState.Added)
                {
                    if (createdAtProp is not null && createdAtProp.ClrType == typeof(DateTime))
                    {
                        var current = (DateTime)(entry.Property("CreatedAt").CurrentValue ?? default(DateTime));
                        if (current == default)
                        {
                            entry.Property("CreatedAt").CurrentValue = utcNow;
                        }
                    }

                    if (updatedAtProp is not null && updatedAtProp.ClrType == typeof(DateTime))
                    {
                        entry.Property("UpdatedAt").CurrentValue = utcNow;
                    }
                }
                else if (entry.State == EntityState.Modified)
                {
                    if (createdAtProp is not null)
                    {
                        entry.Property("CreatedAt").IsModified = false;
                    }

                    if (updatedAtProp is not null && updatedAtProp.ClrType == typeof(DateTime))
                    {
                        entry.Property("UpdatedAt").CurrentValue = utcNow;
                    }
                }
            }
        }

        private static void ApplyRestrictDeleteBehavior(ModelBuilder modelBuilder)
        {
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        private static void ApplyDefaultAuditTimestamps(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var builder = modelBuilder.Entity(entityType.ClrType);

                if (entityType.FindProperty("CreatedAt")?.ClrType == typeof(DateTime))
                {
                    builder.Property("CreatedAt").HasDefaultValueSql("NOW()");
                }

                if (entityType.FindProperty("UpdatedAt")?.ClrType == typeof(DateTime))
                {
                    builder.Property("UpdatedAt").HasDefaultValueSql("NOW()");
                }
            }
        }

        private static void ApplyCheckConstraints(ModelBuilder modelBuilder)
        {
            var constraints = new (Type EntityType, string Name, string Sql)[]
            {
                (typeof(Branch), "CK_branches_code_format", "\"Code\" ~ '^[0-9]{3}$'"),
                (typeof(BranchReceiptCounter), "CK_branch_receipt_counters_last_sequence", "\"LastSequence\" >= 0 AND \"LastSequence\" <= 9999999"),
                (typeof(Course), "CK_courses_fee", "\"Fee\" >= 0"),
                (typeof(Student), "CK_students_discount_percent", "\"DiscountPercent\" >= 0 AND \"DiscountPercent\" <= 100"),
                (typeof(Student), "CK_students_total_fee", "\"TotalFee\" >= 0"),
                (typeof(Student), "CK_students_total_discount", "\"TotalDiscount\" >= 0"),
                (typeof(Student), "CK_students_total_payable", "\"TotalPayable\" >= 0"),
                (typeof(StudentCourse), "CK_student_courses_fee_snapshot", "\"FeeSnapshot\" >= 0"),
                (typeof(StudentCourse), "CK_student_courses_discount_amount", "\"DiscountAmount\" >= 0"),
                (typeof(StudentCourse), "CK_student_courses_payable_amount", "\"PayableAmount\" >= 0"),
                (typeof(Payment), "CK_payments_receipt_number_format", "\"ReceiptNumber\" ~ '^[0-9]{10}$'"),
                (typeof(Payment), "CK_payments_amount", "\"Amount\" > 0"),
                (typeof(PaymentReversal), "CK_payment_reversals_reason_non_empty", "LENGTH(TRIM(\"Reason\")) > 0")
            };

            foreach (var group in constraints.GroupBy(c => c.EntityType))
            {
                modelBuilder.Entity(group.Key, entity =>
                {
                    entity.ToTable(t =>
                    {
                        foreach (var (_, name, sql) in group)
                        {
                            t.HasCheckConstraint(name, sql);
                        }
                    });
                });
            }
        }
    }
}
