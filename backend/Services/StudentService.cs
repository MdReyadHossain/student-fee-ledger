using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Exceptions;
using backend.Helpers.Utils;
using backend.Interfaces.Repository;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using backend.Models.Entities;

namespace backend.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IBranchRepository _branchRepository;
        private readonly IProgramRepository _programRepository;

        public StudentService(
            IStudentRepository studentRepository,
            IBranchRepository branchRepository,
            IProgramRepository programRepository)
        {
            _studentRepository = studentRepository;
            _branchRepository = branchRepository;
            _programRepository = programRepository;
        }

        public async Task<ServiceReturn<StudentDetailDto>> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Request body is required.");
            }

            var name = request.Name?.Trim() ?? string.Empty;
            var mobile = request.Mobile?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Student name is required.");
            }

            if (name.Length > 150)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Student name cannot exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(mobile))
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Mobile number is required.");
            }

            if (mobile.Length > 20)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Mobile number cannot exceed 20 characters.");
            }

            if (request.BranchId <= 0)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid enrolled branch ID is required.");
            }

            if (request.ProgramId <= 0)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid program ID is required.");
            }

            var distinctCourseIds = request.CourseIds?.Distinct().ToList() ?? new List<long>();
            if (distinctCourseIds.Count == 0 || distinctCourseIds.Any(id => id <= 0))
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, "At least one valid course must be selected.");
            }

            var branch = await _branchRepository.GetByIdAsync(request.BranchId, cancellationToken);
            if (branch is null)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_NOT_FOUND, $"Branch with ID {request.BranchId} was not found.");
            }

            var program = await _programRepository.GetByIdAsync(request.ProgramId, cancellationToken);
            if (program is null)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_NOT_FOUND, $"Program with ID {request.ProgramId} was not found.");
            }

            if (await _studentRepository.ExistsByMobileAndProgramAsync(mobile, request.ProgramId, cancellationToken))
            {
                return ServiceReturn<StudentDetailDto>.Fail(
                    CoreConstant.RESPONSE_CONFLICT,
                    $"Student with mobile '{mobile}' is already enrolled in program '{program.Name}'.");
            }

            var courses = await _programRepository.GetCoursesByIdsAsync(distinctCourseIds, cancellationToken);
            if (courses.Count != distinctCourseIds.Count)
            {
                var foundIds = courses.Select(c => c.Id).ToHashSet();
                var missingIds = distinctCourseIds.Where(id => !foundIds.Contains(id));
                return ServiceReturn<StudentDetailDto>.Fail(
                    CoreConstant.RESPONSE_NOT_FOUND,
                    $"One or more selected courses were not found: {string.Join(", ", missingIds)}.");
            }

            if (courses.Any(c => c.ProgramId != request.ProgramId))
            {
                return ServiceReturn<StudentDetailDto>.Fail(
                    CoreConstant.RESPONSE_ERROR,
                    "All selected courses must belong to the chosen program.");
            }

            DiscountCalculationResult discountCalc;
            try
            {
                discountCalc = DiscountCalculator.Calculate(
                    courses.Select(c => (c.Id, c.Name, c.Fee)).ToList(),
                    request.DiscountPercent);
            }
            catch (BadRequestException ex)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_ERROR, ex.Message);
            }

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
                EnrolledAt = DateTime.UtcNow,
                StudentCourses = discountCalc.Courses.Select(c => new StudentCourse
                {
                    CourseId = c.CourseId,
                    CourseNameSnapshot = c.CourseName,
                    FeeSnapshot = c.Fee,
                    DiscountAmount = c.Discount,
                    PayableAmount = c.Payable
                }).ToList()
            };

            await _studentRepository.CreateEnrollmentAsync(student, cancellationToken);

            var detail = new StudentDetailDto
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

            return ServiceReturn<StudentDetailDto>.Ok(
                detail,
                "Successfully enrolled student!",
                CoreConstant.RESPONSE_CREATED);
        }

        public async Task<ServiceReturn<WithPagination<StudentSummaryDto>>> GetAllStudentsAsync(
            int page = 1,
            int perPage = 10,
            string? searchKey = null,
            CancellationToken cancellationToken = default)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedPerPage = perPage < 1 ? CoreConstant.PER_PAGE_ITEMS : Math.Min(perPage, 100);

            var paginatedStudents = await _studentRepository.GetPaginatedStudentsAsync(
                normalizedPage,
                normalizedPerPage,
                searchKey,
                cancellationToken);

            var rows = paginatedStudents.Rows.Select(s =>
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

            var result = new WithPagination<StudentSummaryDto>
            {
                Rows = rows,
                Count = paginatedStudents.Count,
                Page = paginatedStudents.Page,
                PerPage = paginatedStudents.PerPage,
                Pages = paginatedStudents.Pages
            };

            return ServiceReturn<WithPagination<StudentSummaryDto>>.Ok(result, "Successfully found data");
        }

        public async Task<ServiceReturn<StudentDetailDto>> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
        {
            var student = await _studentRepository.GetByIdWithDetailsAsync(studentId, cancellationToken);
            if (student is null)
            {
                return ServiceReturn<StudentDetailDto>.Fail(CoreConstant.RESPONSE_NOT_FOUND, $"Student with ID {studentId} was not found.");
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

            var detail = new StudentDetailDto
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

            return ServiceReturn<StudentDetailDto>.Ok(detail, "Successfully found student!");
        }
    }
}
