using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using backend.Models.Entities;

namespace backend.Interfaces.Repository
{
    public interface IReportRepository
    {
        Task<List<Payment>> GetPaymentsForBranchRangeAsync(
            long branchId,
            DateTime startUtc,
            DateTime endUtc,
            CancellationToken cancellationToken = default);

        Task<List<PaymentReversal>> GetReversalsForBranchRangeAsync(
            long branchId,
            DateTime startUtc,
            DateTime endUtc,
            CancellationToken cancellationToken = default);

        Task<List<Student>> GetStudentsWithPaymentsByEnrolledBranchAsync(
            long branchId,
            CancellationToken cancellationToken = default);
    }
}
