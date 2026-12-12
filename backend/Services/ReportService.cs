using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Exceptions;
using backend.Helpers.Utils;
using backend.Interfaces.Repository;
using backend.Interfaces.Service;
using backend.Models.DTOs;

namespace backend.Services
{
    public class ReportService : IReportService
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IReportRepository _reportRepository;

        public ReportService(IBranchRepository branchRepository, IReportRepository reportRepository)
        {
            _branchRepository = branchRepository;
            _reportRepository = reportRepository;
        }

        public async Task<ServiceReturn<DailyCollectionReportDto>> GetDailyCollectionAsync(
            long branchId,
            string? date,
            CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                return ServiceReturn<DailyCollectionReportDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid branch ID is required.");
            }

            var effectiveDate = string.IsNullOrWhiteSpace(date)
                ? DhakaTimeHelper.GetDhakaTodayDateString()
                : date.Trim();

            DateTime startUtc;
            DateTime endUtc;
            try
            {
                (startUtc, endUtc) = DhakaTimeHelper.GetUtcDayBoundsForDhakaDate(effectiveDate);
            }
            catch (BadRequestException ex)
            {
                return ServiceReturn<DailyCollectionReportDto>.Fail(CoreConstant.RESPONSE_ERROR, ex.Message);
            }

            var branch = await _branchRepository.GetByIdAsync(branchId, cancellationToken);
            if (branch is null)
            {
                return ServiceReturn<DailyCollectionReportDto>.Fail(
                    CoreConstant.RESPONSE_NOT_FOUND,
                    $"Branch with ID {branchId} was not found.");
            }

            var payments = await _reportRepository.GetPaymentsForBranchRangeAsync(branchId, startUtc, endUtc, cancellationToken);
            var reversals = await _reportRepository.GetReversalsForBranchRangeAsync(branchId, startUtc, endUtc, cancellationToken);

            var paymentItems = payments.Select(p => new DailyCollectionPaymentItemDto
            {
                PaymentId = p.Id,
                ReceiptNumber = p.ReceiptNumber,
                StudentId = p.StudentId,
                StudentName = p.Student.Name,
                StudentMobile = p.Student.Mobile,
                Amount = p.Amount,
                ReceivedAt = p.ReceivedAt,
                IsReversed = p.Reversal is not null
            }).ToList();

            var reversalItems = reversals.Select(r => new DailyCollectionReversalItemDto
            {
                ReversalId = r.Id,
                PaymentId = r.PaymentId,
                OriginalReceiptNumber = r.Payment.ReceiptNumber,
                StudentId = r.Payment.StudentId,
                StudentName = r.Payment.Student.Name,
                StudentMobile = r.Payment.Student.Mobile,
                Amount = r.Payment.Amount,
                Reason = r.Reason,
                ReversedAt = r.ReversedAt
            }).ToList();

            var totalCollected = paymentItems.Sum(p => p.Amount);
            var totalReversed = reversalItems.Sum(r => r.Amount);

            var report = new DailyCollectionReportDto
            {
                BranchId = branch.Id,
                BranchName = branch.Name,
                Date = effectiveDate,
                TotalCollected = totalCollected,
                TotalReversed = totalReversed,
                NetCollection = totalCollected - totalReversed,
                Payments = paymentItems,
                Reversals = reversalItems
            };

            return ServiceReturn<DailyCollectionReportDto>.Ok(report, "Successfully generated daily collection report!");
        }

        public async Task<ServiceReturn<BranchDueReportDto>> GetBranchDueReportAsync(
            long branchId,
            CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                return ServiceReturn<BranchDueReportDto>.Fail(CoreConstant.RESPONSE_ERROR, "Valid branch ID is required.");
            }

            var branch = await _branchRepository.GetByIdAsync(branchId, cancellationToken);
            if (branch is null)
            {
                return ServiceReturn<BranchDueReportDto>.Fail(
                    CoreConstant.RESPONSE_NOT_FOUND,
                    $"Branch with ID {branchId} was not found.");
            }

            var students = await _reportRepository.GetStudentsWithPaymentsByEnrolledBranchAsync(branchId, cancellationToken);

            var studentFinancials = students.Select(s =>
            {
                var totalPaid = s.Payments
                    .Where(p => p.Reversal == null)
                    .Sum(p => p.Amount);

                var due = s.TotalPayable - totalPaid;

                return new
                {
                    s.ProgramId,
                    ProgramName = s.Program.Name,
                    s.TotalPayable,
                    TotalPaid = totalPaid,
                    Due = due
                };
            }).ToList();

            var programGroups = studentFinancials
                .GroupBy(x => new { x.ProgramId, x.ProgramName })
                .OrderBy(g => g.Key.ProgramName)
                .Select(g => new ProgramDueSummaryDto
                {
                    ProgramId = g.Key.ProgramId,
                    ProgramName = g.Key.ProgramName,
                    TotalStudents = g.Count(),
                    StudentsWithDue = g.Count(x => x.Due > 0),
                    TotalPayable = g.Sum(x => x.TotalPayable),
                    TotalPaid = g.Sum(x => x.TotalPaid),
                    TotalDue = g.Sum(x => x.Due)
                })
                .ToList();

            var report = new BranchDueReportDto
            {
                BranchId = branch.Id,
                BranchName = branch.Name,
                TotalStudents = studentFinancials.Count,
                StudentsWithDue = studentFinancials.Count(x => x.Due > 0),
                GrandTotalPayable = studentFinancials.Sum(x => x.TotalPayable),
                GrandTotalPaid = studentFinancials.Sum(x => x.TotalPaid),
                GrandTotalDue = studentFinancials.Sum(x => x.Due),
                Programs = programGroups
            };

            return ServiceReturn<BranchDueReportDto>.Ok(report, "Successfully generated branch due report!");
        }
    }
}
