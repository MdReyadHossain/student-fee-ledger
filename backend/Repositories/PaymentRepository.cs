using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Repository;
using backend.Models;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _db;

        public PaymentRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<IDbContextTransaction> BeginReadCommittedTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_db.Database.IsRelational())
            {
                return _db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
            }

            return _db.Database.BeginTransactionAsync(cancellationToken);
        }

        public Task<Student?> LockStudentRowAsync(long studentId, CancellationToken cancellationToken = default)
        {
            if (_db.Database.IsRelational())
            {
                return _db.Students
                    .FromSqlInterpolated($"SELECT * FROM \"Students\" WHERE \"Id\" = {studentId} FOR UPDATE")
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return _db.Students.FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        }

        public async Task<int> GetNonReversedTotalPaidAsync(long studentId, CancellationToken cancellationToken = default)
        {
            return await _db.Payments
                .Where(p => p.StudentId == studentId && p.Reversal == null)
                .SumAsync(p => (int?)p.Amount, cancellationToken) ?? 0;
        }

        public Task<BranchReceiptCounter?> LockBranchCounterRowAsync(long branchId, CancellationToken cancellationToken = default)
        {
            if (_db.Database.IsRelational())
            {
                return _db.BranchReceiptCounters
                    .FromSqlInterpolated($"SELECT * FROM \"BranchReceiptCounters\" WHERE \"BranchId\" = {branchId} FOR UPDATE")
                    .FirstOrDefaultAsync(cancellationToken);
            }

            return _db.BranchReceiptCounters.FirstOrDefaultAsync(c => c.BranchId == branchId, cancellationToken);
        }

        public Task<Branch?> GetBranchByIdAsync(long branchId, CancellationToken cancellationToken = default)
        {
            return _db.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == branchId, cancellationToken);
        }

        public Task<Payment?> GetPaymentWithBranchAsync(long paymentId, CancellationToken cancellationToken = default)
        {
            return _db.Payments
                .AsNoTracking()
                .Include(p => p.Branch)
                .FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken);
        }

        public Task<bool> IsPaymentReversedAsync(long paymentId, CancellationToken cancellationToken = default)
        {
            return _db.PaymentReversals.AnyAsync(pr => pr.PaymentId == paymentId, cancellationToken);
        }

        public Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            _db.Payments.Add(payment);
            return Task.CompletedTask;
        }

        public Task AddReversalAsync(PaymentReversal reversal, CancellationToken cancellationToken = default)
        {
            _db.PaymentReversals.Add(reversal);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _db.SaveChangesAsync(cancellationToken);
        }
    }
}
