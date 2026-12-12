using System.Threading;
using System.Threading.Tasks;
using backend.Models.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Interfaces.Repository
{
    public interface IPaymentRepository
    {
        Task<IDbContextTransaction> BeginReadCommittedTransactionAsync(CancellationToken cancellationToken = default);
        Task<Student?> LockStudentRowAsync(long studentId, CancellationToken cancellationToken = default);
        Task<int> GetNonReversedTotalPaidAsync(long studentId, CancellationToken cancellationToken = default);
        Task<BranchReceiptCounter?> LockBranchCounterRowAsync(long branchId, CancellationToken cancellationToken = default);
        Task<Branch?> GetBranchByIdAsync(long branchId, CancellationToken cancellationToken = default);
        Task<Payment?> GetPaymentWithBranchAsync(long paymentId, CancellationToken cancellationToken = default);
        Task<bool> IsPaymentReversedAsync(long paymentId, CancellationToken cancellationToken = default);
        Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task AddReversalAsync(PaymentReversal reversal, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
