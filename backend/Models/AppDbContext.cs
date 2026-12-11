using backend_asp_template.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Models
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureBranch(modelBuilder);
            ConfigureBranchReceiptCounter(modelBuilder);
            ConfigureProgram(modelBuilder);
            ConfigureCourse(modelBuilder);
            ConfigureStudent(modelBuilder);
            ConfigureStudentCourse(modelBuilder);
            ConfigurePayment(modelBuilder);
            ConfigurePaymentReversal(modelBuilder);
        }

        private static void ConfigureBranch(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(entity =>
            {
                entity.ToTable("branches", t =>
                {
                    t.HasCheckConstraint("CK_branches_code_format", "code ~ '^[0-9]{3}$'");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(3).IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Name).IsUnique();
            });
        }

        private static void ConfigureBranchReceiptCounter(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BranchReceiptCounter>(entity =>
            {
                entity.ToTable("branch_receipt_counters", t =>
                {
                    t.HasCheckConstraint(
                        "CK_branch_receipt_counters_last_sequence",
                        "last_sequence >= 0 AND last_sequence <= 9999999");
                });

                entity.HasKey(e => e.BranchId);
                entity.Property(e => e.BranchId).HasColumnName("branch_id");
                entity.Property(e => e.LastSequence)
                    .HasColumnName("last_sequence")
                    .HasDefaultValue(0L)
                    .IsRequired();

                entity.HasOne(e => e.Branch)
                    .WithOne(b => b.ReceiptCounter)
                    .HasForeignKey<BranchReceiptCounter>(e => e.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigureProgram(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.Program>(entity =>
            {
                entity.ToTable("programs");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => e.Name).IsUnique();
            });
        }

        private static void ConfigureCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("courses", t =>
                {
                    t.HasCheckConstraint("CK_courses_fee", "fee >= 0");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.ProgramId).HasColumnName("program_id").IsRequired();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                entity.Property(e => e.Fee).HasColumnName("fee").IsRequired();
                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();
                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => new { e.ProgramId, e.Name }).IsUnique();

                entity.HasOne(e => e.Program)
                    .WithMany(p => p.Courses)
                    .HasForeignKey(e => e.ProgramId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigureStudent(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("students", t =>
                {
                    t.HasCheckConstraint("CK_students_discount_percent", "discount_percent >= 0 AND discount_percent <= 100");
                    t.HasCheckConstraint("CK_students_total_fee", "total_fee >= 0");
                    t.HasCheckConstraint("CK_students_total_discount", "total_discount >= 0");
                    t.HasCheckConstraint("CK_students_total_payable", "total_payable >= 0");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
                entity.Property(e => e.Mobile).HasColumnName("mobile").HasMaxLength(20).IsRequired();
                entity.Property(e => e.EnrolledBranchId).HasColumnName("enrolled_branch_id").IsRequired();
                entity.Property(e => e.ProgramId).HasColumnName("program_id").IsRequired();
                entity.Property(e => e.DiscountPercent)
                    .HasColumnName("discount_percent")
                    .HasPrecision(5, 2)
                    .HasDefaultValue(0.00m)
                    .IsRequired();
                entity.Property(e => e.TotalFee).HasColumnName("total_fee").IsRequired();
                entity.Property(e => e.TotalDiscount).HasColumnName("total_discount").IsRequired();
                entity.Property(e => e.TotalPayable).HasColumnName("total_payable").IsRequired();
                entity.Property(e => e.EnrolledAt)
                    .HasColumnName("enrolled_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => new { e.Mobile, e.ProgramId }).IsUnique();
                entity.HasIndex(e => e.Name).HasDatabaseName("idx_students_name");
                entity.HasIndex(e => e.Mobile).HasDatabaseName("idx_students_mobile");
                entity.HasIndex(e => e.EnrolledBranchId).HasDatabaseName("idx_students_enrolled_branch");

                entity.HasOne(e => e.EnrolledBranch)
                    .WithMany(b => b.EnrolledStudents)
                    .HasForeignKey(e => e.EnrolledBranchId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Program)
                    .WithMany(p => p.Students)
                    .HasForeignKey(e => e.ProgramId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigureStudentCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>(entity =>
            {
                entity.ToTable("student_courses", t =>
                {
                    t.HasCheckConstraint("CK_student_courses_fee_snapshot", "fee_snapshot >= 0");
                    t.HasCheckConstraint("CK_student_courses_discount_amount", "discount_amount >= 0");
                    t.HasCheckConstraint("CK_student_courses_payable_amount", "payable_amount >= 0");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
                entity.Property(e => e.CourseId).HasColumnName("course_id").IsRequired();
                entity.Property(e => e.CourseNameSnapshot).HasColumnName("course_name_snapshot").HasMaxLength(200).IsRequired();
                entity.Property(e => e.FeeSnapshot).HasColumnName("fee_snapshot").IsRequired();
                entity.Property(e => e.DiscountAmount).HasColumnName("discount_amount").IsRequired();
                entity.Property(e => e.PayableAmount).HasColumnName("payable_amount").IsRequired();

                entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.StudentCourses)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.StudentCourses)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigurePayment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("payments", t =>
                {
                    t.HasCheckConstraint("CK_payments_receipt_number_format", "receipt_number ~ '^[0-9]{10}$'");
                    t.HasCheckConstraint("CK_payments_amount", "amount > 0");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.ReceiptNumber)
                    .HasColumnName("receipt_number")
                    .HasColumnType("char(10)")
                    .IsFixedLength()
                    .HasMaxLength(10)
                    .IsRequired();
                entity.Property(e => e.StudentId).HasColumnName("student_id").IsRequired();
                entity.Property(e => e.BranchId).HasColumnName("branch_id").IsRequired();
                entity.Property(e => e.Amount).HasColumnName("amount").IsRequired();
                entity.Property(e => e.ReceivedAt)
                    .HasColumnName("received_at")
                    .HasColumnType("timestamptz")
                    .IsRequired();
                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => e.ReceiptNumber).IsUnique();
                entity.HasIndex(e => e.StudentId).HasDatabaseName("idx_payments_student_id");
                entity.HasIndex(e => new { e.BranchId, e.ReceivedAt }).HasDatabaseName("idx_payments_branch_received_at");

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Branch)
                    .WithMany(b => b.Payments)
                    .HasForeignKey(e => e.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private static void ConfigurePaymentReversal(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentReversal>(entity =>
            {
                entity.ToTable("payment_reversals", t =>
                {
                    t.HasCheckConstraint("CK_payment_reversals_reason_non_empty", "LENGTH(TRIM(reason)) > 0");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityByDefaultColumn();
                entity.Property(e => e.PaymentId).HasColumnName("payment_id").IsRequired();
                entity.Property(e => e.BranchId).HasColumnName("branch_id").IsRequired();
                entity.Property(e => e.Reason).HasColumnName("reason").HasColumnType("text").IsRequired();
                entity.Property(e => e.ReversedAt)
                    .HasColumnName("reversed_at")
                    .HasColumnType("timestamptz")
                    .HasDefaultValueSql("NOW()")
                    .IsRequired();

                entity.HasIndex(e => e.PaymentId).IsUnique();
                entity.HasIndex(e => new { e.BranchId, e.ReversedAt }).HasDatabaseName("idx_reversals_branch_reversed_at");

                entity.HasOne(e => e.Payment)
                    .WithOne(p => p.Reversal)
                    .HasForeignKey<PaymentReversal>(e => e.PaymentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Branch)
                    .WithMany(b => b.PaymentReversals)
                    .HasForeignKey(e => e.BranchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
