using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Repository;
using backend.Models;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _db;

        public ReportRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Payment>> GetPaymentsForBranchRangeAsync(
            long branchId,
            DateTime startUtc,
            DateTime endUtc,
            CancellationToken cancellationToken = default)
        {
            return _db.Payments
                .AsNoTracking()
                .Include(p => p.Student)
                .Include(p => p.Reversal)
                .Where(p => p.BranchId == branchId && p.ReceivedAt >= startUtc && p.ReceivedAt < endUtc)
                .OrderBy(p => p.ReceivedAt)
                .ThenBy(p => p.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<List<PaymentReversal>> GetReversalsForBranchRangeAsync(
            long branchId,
            DateTime startUtc,
            DateTime endUtc,
            CancellationToken cancellationToken = default)
        {
            return _db.PaymentReversals
                .AsNoTracking()
                .Include(pr => pr.Payment)
                    .ThenInclude(p => p.Student)
                .Where(pr => pr.Payment.BranchId == branchId && pr.ReversedAt >= startUtc && pr.ReversedAt < endUtc)
                .OrderBy(pr => pr.ReversedAt)
                .ThenBy(pr => pr.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<List<Student>> GetStudentsWithPaymentsByEnrolledBranchAsync(
            long branchId,
            CancellationToken cancellationToken = default)
        {
            return _db.Students
                .AsNoTracking()
                .Include(s => s.Program)
                .Include(s => s.Payments)
                    .ThenInclude(p => p.Reversal)
                .Where(s => s.EnrolledBranchId == branchId)
                .ToListAsync(cancellationToken);
        }
    }
}
