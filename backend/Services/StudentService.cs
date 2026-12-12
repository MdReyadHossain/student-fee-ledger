using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Exceptions;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;

        public StudentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<StudentDetailDto> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                throw new BadRequestException("Request body is required.");
            }

            var name = request.Name?.Trim() ?? string.Empty;
            var mobile = request.Mobile?.Trim() ?? string.Empty;

            var validationErrors = new Dictionary<string, string[]>();
            if (string.IsNullOrWhiteSpace(name))
            {
                validationErrors["name"] = new[] { "Student name is required." };
            }
            else if (name.Length > 150)
            {
                validationErrors["name"] = new[] { "Student name cannot exceed 150 characters." };
            }

            if (string.IsNullOrWhiteSpace(mobile))
            {
                validationErrors["mobile"] = new[] { "Mobile number is required." };
            }
            else if (mobile.Length > 20)
            {
                validationErrors["mobile"] = new[] { "Mobile number cannot exceed 20 characters." };
            }

            if (request.BranchId <= 0)
            {
                validationErrors["branchId"] = new[] { "Valid enrolled branch ID is required." };
            }

            if (request.ProgramId <= 0)
            {
                validationErrors["programId"] = new[] { "Valid program ID is required." };
            }

            var distinctCourseIds = request.CourseIds?.Distinct().ToList() ?? new List<long>();
            if (distinctCourseIds.Count == 0 || distinctCourseIds.Any(id => id <= 0))
            {
                validationErrors["courseIds"] = new[] { "At least one valid course must be selected." };
            }

            if (validationErrors.Count > 0)
            {
                throw new BadRequestException("Student enrollment validation failed.", validationErrors);
            }

            var branch = await _db.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.BranchId, cancellationToken);
            if (branch is null)
            {
                throw new NotFoundException($"Branch with ID {request.BranchId} was not found.");
            }

            var program = await _db.Programs
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.ProgramId, cancellationToken);
            if (program is null)
            {
                throw new NotFoundException($"Program with ID {request.ProgramId} was not found.");
            }

            var duplicateEnrollment = await _db.Students
                .AsNoTracking()
                .AnyAsync(s => s.Mobile == mobile && s.ProgramId == request.ProgramId, cancellationToken);
            if (duplicateEnrollment)
            {
                throw new ConflictException($"Student with mobile '{mobile}' is already enrolled in program '{program.Name}'.");
            }

            var courses = await _db.Courses
                .AsNoTracking()
                .Where(c => distinctCourseIds.Contains(c.Id))
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);

            if (courses.Count != distinctCourseIds.Count)
            {
                var foundIds = courses.Select(c => c.Id).ToHashSet();
                var missingIds = distinctCourseIds.Where(id => !foundIds.Contains(id));
                throw new NotFoundException($"One or more selected courses were not found: {string.Join(", ", missingIds)}.");
            }

            if (courses.Any(c => c.ProgramId != request.ProgramId))
            {
                throw new BadRequestException("All selected courses must belong to the chosen program.", new Dictionary<string, string[]>
                {
                    ["courseIds"] = new[] { "Selected courses must belong to the chosen program." }
                });
            }

            var discountCalc = DiscountCalculator.Calculate(
                courses.Select(c => (c.Id, c.Name, c.Fee)).ToList(),
                request.DiscountPercent);

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            var now = DateTime.UtcNow;
            var student = new Student
            {
                Name = name,
                Mobile = mobile,
                EnrolledBranchId = branch.Id,
                ProgramId = program.Id,
                DiscountPercent = discountCalc.DiscountPercent,
                TotalFee = discountCalc.TotalFee,
                TotalDiscount = discountCalc.TotalDiscount,
                TotalPayable = discountCalc.TotalPayable,
                EnrolledAt = now,
                StudentCourses = discountCalc.Courses.Select(c => new StudentCourse
                {
                    CourseId = c.CourseId,
                    CourseNameSnapshot = c.CourseName,
                    FeeSnapshot = c.Fee,
                    DiscountAmount = c.Discount,
                    PayableAmount = c.Payable
                }).ToList()
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new StudentDetailDto
            {
                Id = student.Id,
                Name = student.Name,
                Mobile = student.Mobile,
                BranchId = branch.Id,
                BranchName = branch.Name,
                ProgramId = program.Id,
                ProgramName = program.Name,
                DiscountPercent = student.DiscountPercent,
                TotalFee = student.TotalFee,
                TotalDiscount = student.TotalDiscount,
                TotalPayable = student.TotalPayable,
                TotalPaid = 0,
                Due = student.TotalPayable,
                EnrolledAt = student.EnrolledAt,
                Courses = student.StudentCourses
                    .OrderBy(sc => sc.Id)
                    .Select(sc => new StudentCourseBreakdownDto
                    {
                        CourseId = sc.CourseId,
                        CourseName = sc.CourseNameSnapshot,
                        Fee = sc.FeeSnapshot,
                        Discount = sc.DiscountAmount,
                        Payable = sc.PayableAmount
                    })
                    .ToList(),
                Payments = new List<StudentPaymentDto>()
            };
        }

        public async Task<WithPagination<StudentSummaryDto>> GetAllStudentsAsync(
            int page = 1,
            int perPage = 10,
            string? searchKey = null,
            CancellationToken cancellationToken = default)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedPerPage = perPage < 1 ? 10 : Math.Min(perPage, 100);

            var query = _db.Students
                .AsNoTracking()
                .Include(s => s.EnrolledBranch)
                .Include(s => s.Program)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Reversal)
                .AsQueryable();

            var term = searchKey?.Trim();
            if (!string.IsNullOrWhiteSpace(term))
            {
                var lowerTerm = term.ToLower();
                query = query.Where(s =>
                    s.Name.ToLower().Contains(lowerTerm) ||
                    s.Mobile.ToLower().Contains(lowerTerm));
            }

            var count = await query.CountAsync(cancellationToken);
            var students = await query
                .OrderByDescending(s => s.Id)
                .Skip((normalizedPage - 1) * normalizedPerPage)
                .Take(normalizedPerPage)
                .ToListAsync(cancellationToken);

            var rows = students.Select(s =>
            {
                var totalPaid = s.Payments
                    .Where(p => p.Reversal == null)
                    .Sum(p => p.Amount);

                return new StudentSummaryDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Mobile = s.Mobile,
                    BranchId = s.EnrolledBranchId,
                    BranchName = s.EnrolledBranch.Name,
                    ProgramId = s.ProgramId,
                    ProgramName = s.Program.Name,
                    DiscountPercent = s.DiscountPercent,
                    TotalFee = s.TotalFee,
                    TotalDiscount = s.TotalDiscount,
                    TotalPayable = s.TotalPayable,
                    TotalPaid = totalPaid,
                    Due = s.TotalPayable - totalPaid,
                    EnrolledAt = s.EnrolledAt
                };
            }).ToList();

            return new WithPagination<StudentSummaryDto>
            {
                Rows = rows,
                Count = count,
                Page = normalizedPage,
                PerPage = normalizedPerPage,
                Pages = (int)Math.Ceiling(count / (double)normalizedPerPage)
            };
        }

        public async Task<StudentDetailDto> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
        {
            var student = await _db.Students
                .AsNoTracking()
                .Include(s => s.EnrolledBranch)
                .Include(s => s.Program)
                .Include(s => s.StudentCourses)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Branch)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Reversal)
                        .ThenInclude(r => r!.Branch)
                .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

            if (student is null)
            {
                throw new NotFoundException($"Student with ID {studentId} was not found.");
            }

            var totalPaid = student.Payments
                .Where(p => p.Reversal == null)
                .Sum(p => p.Amount);

            var payments = student.Payments
                .OrderBy(p => p.ReceivedAt)
                .ThenBy(p => p.Id)
                .Select(p => new StudentPaymentDto
                {
                    Id = p.Id,
                    ReceiptNumber = p.ReceiptNumber,
                    StudentId = p.StudentId,
                    BranchId = p.BranchId,
                    BranchName = p.Branch.Name,
                    Amount = p.Amount,
                    ReceivedAt = p.ReceivedAt,
                    CreatedAt = p.CreatedAt,
                    IsReversed = p.Reversal is not null,
                    Reversal = p.Reversal is null
                        ? null
                        : new PaymentReversalInfoDto
                        {
                            Id = p.Reversal.Id,
                            BranchId = p.Reversal.BranchId,
                            BranchName = p.Reversal.Branch.Name,
                            Reason = p.Reversal.Reason,
                            ReversedAt = p.Reversal.ReversedAt
                        }
                })
                .ToList();

            return new StudentDetailDto
            {
                Id = student.Id,
                Name = student.Name,
                Mobile = student.Mobile,
                BranchId = student.EnrolledBranchId,
                BranchName = student.EnrolledBranch.Name,
                ProgramId = student.ProgramId,
                ProgramName = student.Program.Name,
                DiscountPercent = student.DiscountPercent,
                TotalFee = student.TotalFee,
                TotalDiscount = student.TotalDiscount,
                TotalPayable = student.TotalPayable,
                TotalPaid = totalPaid,
                Due = student.TotalPayable - totalPaid,
                EnrolledAt = student.EnrolledAt,
                Courses = student.StudentCourses
                    .OrderBy(sc => sc.Id)
                    .Select(sc => new StudentCourseBreakdownDto
                    {
                        CourseId = sc.CourseId,
                        CourseName = sc.CourseNameSnapshot,
                        Fee = sc.FeeSnapshot,
                        Discount = sc.DiscountAmount,
                        Payable = sc.PayableAmount
                    })
                    .ToList(),
                Payments = payments
            };
        }
    }
}
