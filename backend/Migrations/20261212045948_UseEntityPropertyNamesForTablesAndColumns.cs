using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class UseEntityPropertyNamesForTablesAndColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_branch_receipt_counters_branches_branch_id",
                table: "branch_receipt_counters");

            migrationBuilder.DropForeignKey(
                name: "FK_courses_programs_program_id",
                table: "courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Logins_Users_UserId",
                table: "Logins");

            migrationBuilder.DropForeignKey(
                name: "FK_payment_reversals_branches_branch_id",
                table: "payment_reversals");

            migrationBuilder.DropForeignKey(
                name: "FK_payment_reversals_payments_payment_id",
                table: "payment_reversals");

            migrationBuilder.DropForeignKey(
                name: "FK_payments_branches_branch_id",
                table: "payments");

            migrationBuilder.DropForeignKey(
                name: "FK_payments_students_student_id",
                table: "payments");

            migrationBuilder.DropForeignKey(
                name: "FK_student_courses_courses_course_id",
                table: "student_courses");

            migrationBuilder.DropForeignKey(
                name: "FK_student_courses_students_student_id",
                table: "student_courses");

            migrationBuilder.DropForeignKey(
                name: "FK_students_branches_enrolled_branch_id",
                table: "students");

            migrationBuilder.DropForeignKey(
                name: "FK_students_programs_program_id",
                table: "students");

            migrationBuilder.DropForeignKey(
                name: "FK_VerificationEmails_Users_UserId",
                table: "VerificationEmails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_students",
                table: "students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_discount_percent",
                table: "students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_discount",
                table: "students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_fee",
                table: "students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_payable",
                table: "students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_programs",
                table: "programs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_payments",
                table: "payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payments_amount",
                table: "payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payments_receipt_number_format",
                table: "payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_courses",
                table: "courses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_courses_fee",
                table: "courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_branches",
                table: "branches");

            migrationBuilder.DropCheckConstraint(
                name: "CK_branches_code_format",
                table: "branches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_student_courses",
                table: "student_courses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_discount_amount",
                table: "student_courses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_fee_snapshot",
                table: "student_courses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_payable_amount",
                table: "student_courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_payment_reversals",
                table: "payment_reversals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payment_reversals_reason_non_empty",
                table: "payment_reversals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_branch_receipt_counters",
                table: "branch_receipt_counters");

            migrationBuilder.DropCheckConstraint(
                name: "CK_branch_receipt_counters_last_sequence",
                table: "branch_receipt_counters");

            migrationBuilder.RenameTable(
                name: "students",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "programs",
                newName: "Programs");

            migrationBuilder.RenameTable(
                name: "payments",
                newName: "Payments");

            migrationBuilder.RenameTable(
                name: "courses",
                newName: "Courses");

            migrationBuilder.RenameTable(
                name: "branches",
                newName: "Branches");

            migrationBuilder.RenameTable(
                name: "student_courses",
                newName: "StudentCourses");

            migrationBuilder.RenameTable(
                name: "payment_reversals",
                newName: "PaymentReversals");

            migrationBuilder.RenameTable(
                name: "branch_receipt_counters",
                newName: "BranchReceiptCounters");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Students",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "mobile",
                table: "Students",
                newName: "Mobile");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Students",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Students",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "total_payable",
                table: "Students",
                newName: "TotalPayable");

            migrationBuilder.RenameColumn(
                name: "total_fee",
                table: "Students",
                newName: "TotalFee");

            migrationBuilder.RenameColumn(
                name: "total_discount",
                table: "Students",
                newName: "TotalDiscount");

            migrationBuilder.RenameColumn(
                name: "program_id",
                table: "Students",
                newName: "ProgramId");

            migrationBuilder.RenameColumn(
                name: "enrolled_branch_id",
                table: "Students",
                newName: "EnrolledBranchId");

            migrationBuilder.RenameColumn(
                name: "enrolled_at",
                table: "Students",
                newName: "EnrolledAt");

            migrationBuilder.RenameColumn(
                name: "discount_percent",
                table: "Students",
                newName: "DiscountPercent");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Students",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_students_program_id",
                table: "Students",
                newName: "IX_Students_ProgramId");

            migrationBuilder.RenameIndex(
                name: "IX_students_mobile_program_id",
                table: "Students",
                newName: "IX_Students_Mobile_ProgramId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Programs",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Programs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Programs",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Programs",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_programs_name",
                table: "Programs",
                newName: "IX_Programs_Name");

            migrationBuilder.RenameColumn(
                name: "amount",
                table: "Payments",
                newName: "Amount");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Payments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Payments",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "student_id",
                table: "Payments",
                newName: "StudentId");

            migrationBuilder.RenameColumn(
                name: "received_at",
                table: "Payments",
                newName: "ReceivedAt");

            migrationBuilder.RenameColumn(
                name: "receipt_number",
                table: "Payments",
                newName: "ReceiptNumber");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Payments",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "branch_id",
                table: "Payments",
                newName: "BranchId");

            migrationBuilder.RenameIndex(
                name: "IX_payments_receipt_number",
                table: "Payments",
                newName: "IX_Payments_ReceiptNumber");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Courses",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "fee",
                table: "Courses",
                newName: "Fee");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Courses",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Courses",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "program_id",
                table: "Courses",
                newName: "ProgramId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Courses",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_courses_program_id_name",
                table: "Courses",
                newName: "IX_Courses_ProgramId_Name");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Branches",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "Branches",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Branches",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Branches",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Branches",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_branches_name",
                table: "Branches",
                newName: "IX_Branches_Name");

            migrationBuilder.RenameIndex(
                name: "IX_branches_code",
                table: "Branches",
                newName: "IX_Branches_Code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "StudentCourses",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "StudentCourses",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "student_id",
                table: "StudentCourses",
                newName: "StudentId");

            migrationBuilder.RenameColumn(
                name: "payable_amount",
                table: "StudentCourses",
                newName: "PayableAmount");

            migrationBuilder.RenameColumn(
                name: "fee_snapshot",
                table: "StudentCourses",
                newName: "FeeSnapshot");

            migrationBuilder.RenameColumn(
                name: "discount_amount",
                table: "StudentCourses",
                newName: "DiscountAmount");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "StudentCourses",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "course_name_snapshot",
                table: "StudentCourses",
                newName: "CourseNameSnapshot");

            migrationBuilder.RenameColumn(
                name: "course_id",
                table: "StudentCourses",
                newName: "CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_student_courses_student_id_course_id",
                table: "StudentCourses",
                newName: "IX_StudentCourses_StudentId_CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_student_courses_course_id",
                table: "StudentCourses",
                newName: "IX_StudentCourses_CourseId");

            migrationBuilder.RenameColumn(
                name: "reason",
                table: "PaymentReversals",
                newName: "Reason");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "PaymentReversals",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "PaymentReversals",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "reversed_at",
                table: "PaymentReversals",
                newName: "ReversedAt");

            migrationBuilder.RenameColumn(
                name: "payment_id",
                table: "PaymentReversals",
                newName: "PaymentId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "PaymentReversals",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "branch_id",
                table: "PaymentReversals",
                newName: "BranchId");

            migrationBuilder.RenameIndex(
                name: "IX_payment_reversals_payment_id",
                table: "PaymentReversals",
                newName: "IX_PaymentReversals_PaymentId");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "BranchReceiptCounters",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "last_sequence",
                table: "BranchReceiptCounters",
                newName: "LastSequence");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "BranchReceiptCounters",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "branch_id",
                table: "BranchReceiptCounters",
                newName: "BranchId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "VerificationEmails",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VerificationEmails",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Students",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EnrolledAt",
                table: "Students",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercent",
                table: "Students",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0.00m);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Students",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Programs",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Programs",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Payments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReceivedAt",
                table: "Payments",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamptz");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Payments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Logins",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Logins",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Courses",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Courses",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Branches",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Branches",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "StudentCourses",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "StudentCourses",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "PaymentReversals",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReversedAt",
                table: "PaymentReversals",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "PaymentReversals",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "BranchReceiptCounters",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<long>(
                name: "LastSequence",
                table: "BranchReceiptCounters",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldDefaultValue: 0L);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "BranchReceiptCounters",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamptz",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Programs",
                table: "Programs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Payments",
                table: "Payments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Branches",
                table: "Branches",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourses",
                table: "StudentCourses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PaymentReversals",
                table: "PaymentReversals",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BranchReceiptCounters",
                table: "BranchReceiptCounters",
                column: "BranchId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_discount_percent",
                table: "Students",
                sql: "\"DiscountPercent\" >= 0 AND \"DiscountPercent\" <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_discount",
                table: "Students",
                sql: "\"TotalDiscount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_fee",
                table: "Students",
                sql: "\"TotalFee\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_payable",
                table: "Students",
                sql: "\"TotalPayable\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payments_amount",
                table: "Payments",
                sql: "\"Amount\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payments_receipt_number_format",
                table: "Payments",
                sql: "\"ReceiptNumber\" ~ '^[0-9]{10}$'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_courses_fee",
                table: "Courses",
                sql: "\"Fee\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_branches_code_format",
                table: "Branches",
                sql: "\"Code\" ~ '^[0-9]{3}$'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_discount_amount",
                table: "StudentCourses",
                sql: "\"DiscountAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_fee_snapshot",
                table: "StudentCourses",
                sql: "\"FeeSnapshot\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_payable_amount",
                table: "StudentCourses",
                sql: "\"PayableAmount\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payment_reversals_reason_non_empty",
                table: "PaymentReversals",
                sql: "LENGTH(TRIM(\"Reason\")) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_branch_receipt_counters_last_sequence",
                table: "BranchReceiptCounters",
                sql: "\"LastSequence\" >= 0 AND \"LastSequence\" <= 9999999");

            migrationBuilder.AddForeignKey(
                name: "FK_BranchReceiptCounters_Branches_BranchId",
                table: "BranchReceiptCounters",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Programs_ProgramId",
                table: "Courses",
                column: "ProgramId",
                principalTable: "Programs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Logins_Users_UserId",
                table: "Logins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentReversals_Branches_BranchId",
                table: "PaymentReversals",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentReversals_Payments_PaymentId",
                table: "PaymentReversals",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Branches_BranchId",
                table: "Payments",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Students_StudentId",
                table: "Payments",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourses_Courses_CourseId",
                table: "StudentCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourses_Students_StudentId",
                table: "StudentCourses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Branches_EnrolledBranchId",
                table: "Students",
                column: "EnrolledBranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Programs_ProgramId",
                table: "Students",
                column: "ProgramId",
                principalTable: "Programs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VerificationEmails_Users_UserId",
                table: "VerificationEmails",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BranchReceiptCounters_Branches_BranchId",
                table: "BranchReceiptCounters");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Programs_ProgramId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Logins_Users_UserId",
                table: "Logins");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentReversals_Branches_BranchId",
                table: "PaymentReversals");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentReversals_Payments_PaymentId",
                table: "PaymentReversals");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Branches_BranchId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Students_StudentId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourses_Courses_CourseId",
                table: "StudentCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourses_Students_StudentId",
                table: "StudentCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Branches_EnrolledBranchId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Programs_ProgramId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_VerificationEmails_Users_UserId",
                table: "VerificationEmails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_discount_percent",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_discount",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_fee",
                table: "Students");

            migrationBuilder.DropCheckConstraint(
                name: "CK_students_total_payable",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Programs",
                table: "Programs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Payments",
                table: "Payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payments_amount",
                table: "Payments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payments_receipt_number_format",
                table: "Payments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_courses_fee",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Branches",
                table: "Branches");

            migrationBuilder.DropCheckConstraint(
                name: "CK_branches_code_format",
                table: "Branches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourses",
                table: "StudentCourses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_discount_amount",
                table: "StudentCourses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_fee_snapshot",
                table: "StudentCourses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_student_courses_payable_amount",
                table: "StudentCourses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PaymentReversals",
                table: "PaymentReversals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_payment_reversals_reason_non_empty",
                table: "PaymentReversals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BranchReceiptCounters",
                table: "BranchReceiptCounters");

            migrationBuilder.DropCheckConstraint(
                name: "CK_branch_receipt_counters_last_sequence",
                table: "BranchReceiptCounters");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "students");

            migrationBuilder.RenameTable(
                name: "Programs",
                newName: "programs");

            migrationBuilder.RenameTable(
                name: "Payments",
                newName: "payments");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "courses");

            migrationBuilder.RenameTable(
                name: "Branches",
                newName: "branches");

            migrationBuilder.RenameTable(
                name: "StudentCourses",
                newName: "student_courses");

            migrationBuilder.RenameTable(
                name: "PaymentReversals",
                newName: "payment_reversals");

            migrationBuilder.RenameTable(
                name: "BranchReceiptCounters",
                newName: "branch_receipt_counters");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "students",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Mobile",
                table: "students",
                newName: "mobile");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "students",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "students",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "TotalPayable",
                table: "students",
                newName: "total_payable");

            migrationBuilder.RenameColumn(
                name: "TotalFee",
                table: "students",
                newName: "total_fee");

            migrationBuilder.RenameColumn(
                name: "TotalDiscount",
                table: "students",
                newName: "total_discount");

            migrationBuilder.RenameColumn(
                name: "ProgramId",
                table: "students",
                newName: "program_id");

            migrationBuilder.RenameColumn(
                name: "EnrolledBranchId",
                table: "students",
                newName: "enrolled_branch_id");

            migrationBuilder.RenameColumn(
                name: "EnrolledAt",
                table: "students",
                newName: "enrolled_at");

            migrationBuilder.RenameColumn(
                name: "DiscountPercent",
                table: "students",
                newName: "discount_percent");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "students",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Students_ProgramId",
                table: "students",
                newName: "IX_students_program_id");

            migrationBuilder.RenameIndex(
                name: "IX_Students_Mobile_ProgramId",
                table: "students",
                newName: "IX_students_mobile_program_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "programs",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "programs",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "programs",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "programs",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Programs_Name",
                table: "programs",
                newName: "IX_programs_name");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "payments",
                newName: "amount");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "payments",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "payments",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "payments",
                newName: "student_id");

            migrationBuilder.RenameColumn(
                name: "ReceivedAt",
                table: "payments",
                newName: "received_at");

            migrationBuilder.RenameColumn(
                name: "ReceiptNumber",
                table: "payments",
                newName: "receipt_number");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "payments",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "payments",
                newName: "branch_id");

            migrationBuilder.RenameIndex(
                name: "IX_Payments_ReceiptNumber",
                table: "payments",
                newName: "IX_payments_receipt_number");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "courses",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Fee",
                table: "courses",
                newName: "fee");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "courses",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "courses",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "ProgramId",
                table: "courses",
                newName: "program_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "courses",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_ProgramId_Name",
                table: "courses",
                newName: "IX_courses_program_id_name");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "branches",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "branches",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "branches",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "branches",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "branches",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Branches_Name",
                table: "branches",
                newName: "IX_branches_name");

            migrationBuilder.RenameIndex(
                name: "IX_Branches_Code",
                table: "branches",
                newName: "IX_branches_code");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "student_courses",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "student_courses",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "student_courses",
                newName: "student_id");

            migrationBuilder.RenameColumn(
                name: "PayableAmount",
                table: "student_courses",
                newName: "payable_amount");

            migrationBuilder.RenameColumn(
                name: "FeeSnapshot",
                table: "student_courses",
                newName: "fee_snapshot");

            migrationBuilder.RenameColumn(
                name: "DiscountAmount",
                table: "student_courses",
                newName: "discount_amount");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "student_courses",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CourseNameSnapshot",
                table: "student_courses",
                newName: "course_name_snapshot");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "student_courses",
                newName: "course_id");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourses_StudentId_CourseId",
                table: "student_courses",
                newName: "IX_student_courses_student_id_course_id");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourses_CourseId",
                table: "student_courses",
                newName: "IX_student_courses_course_id");

            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "payment_reversals",
                newName: "reason");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "payment_reversals",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "payment_reversals",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "ReversedAt",
                table: "payment_reversals",
                newName: "reversed_at");

            migrationBuilder.RenameColumn(
                name: "PaymentId",
                table: "payment_reversals",
                newName: "payment_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "payment_reversals",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "payment_reversals",
                newName: "branch_id");

            migrationBuilder.RenameIndex(
                name: "IX_PaymentReversals_PaymentId",
                table: "payment_reversals",
                newName: "IX_payment_reversals_payment_id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "branch_receipt_counters",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "LastSequence",
                table: "branch_receipt_counters",
                newName: "last_sequence");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "branch_receipt_counters",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "branch_receipt_counters",
                newName: "branch_id");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "VerificationEmails",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VerificationEmails",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "students",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "enrolled_at",
                table: "students",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_percent",
                table: "students",
                type: "numeric(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0.00m,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "students",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "programs",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "programs",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "payments",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "received_at",
                table: "payments",
                type: "timestamptz",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "payments",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Logins",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Logins",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "courses",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "courses",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "branches",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "branches",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "student_courses",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "student_courses",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "payment_reversals",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "reversed_at",
                table: "payment_reversals",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "payment_reversals",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "branch_receipt_counters",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<long>(
                name: "last_sequence",
                table: "branch_receipt_counters",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "branch_receipt_counters",
                type: "timestamptz",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_students",
                table: "students",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_programs",
                table: "programs",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_payments",
                table: "payments",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_courses",
                table: "courses",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_branches",
                table: "branches",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_student_courses",
                table: "student_courses",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_payment_reversals",
                table: "payment_reversals",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_branch_receipt_counters",
                table: "branch_receipt_counters",
                column: "branch_id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_discount_percent",
                table: "students",
                sql: "discount_percent >= 0 AND discount_percent <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_discount",
                table: "students",
                sql: "total_discount >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_fee",
                table: "students",
                sql: "total_fee >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_students_total_payable",
                table: "students",
                sql: "total_payable >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payments_amount",
                table: "payments",
                sql: "amount > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payments_receipt_number_format",
                table: "payments",
                sql: "receipt_number ~ '^[0-9]{10}$'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_courses_fee",
                table: "courses",
                sql: "fee >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_branches_code_format",
                table: "branches",
                sql: "code ~ '^[0-9]{3}$'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_discount_amount",
                table: "student_courses",
                sql: "discount_amount >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_fee_snapshot",
                table: "student_courses",
                sql: "fee_snapshot >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_student_courses_payable_amount",
                table: "student_courses",
                sql: "payable_amount >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_payment_reversals_reason_non_empty",
                table: "payment_reversals",
                sql: "LENGTH(TRIM(reason)) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_branch_receipt_counters_last_sequence",
                table: "branch_receipt_counters",
                sql: "last_sequence >= 0 AND last_sequence <= 9999999");

            migrationBuilder.AddForeignKey(
                name: "FK_branch_receipt_counters_branches_branch_id",
                table: "branch_receipt_counters",
                column: "branch_id",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_courses_programs_program_id",
                table: "courses",
                column: "program_id",
                principalTable: "programs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Logins_Users_UserId",
                table: "Logins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_payment_reversals_branches_branch_id",
                table: "payment_reversals",
                column: "branch_id",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_payment_reversals_payments_payment_id",
                table: "payment_reversals",
                column: "payment_id",
                principalTable: "payments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_payments_branches_branch_id",
                table: "payments",
                column: "branch_id",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_payments_students_student_id",
                table: "payments",
                column: "student_id",
                principalTable: "students",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_courses_courses_course_id",
                table: "student_courses",
                column: "course_id",
                principalTable: "courses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_student_courses_students_student_id",
                table: "student_courses",
                column: "student_id",
                principalTable: "students",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_students_branches_enrolled_branch_id",
                table: "students",
                column: "enrolled_branch_id",
                principalTable: "branches",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_students_programs_program_id",
                table: "students",
                column: "program_id",
                principalTable: "programs",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VerificationEmails_Users_UserId",
                table: "VerificationEmails",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
