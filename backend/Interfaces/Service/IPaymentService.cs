using System.Threading;
using System.Threading.Tasks;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IPaymentService
    {
        Task<IdempotentResult<StudentPaymentDto>> CollectPaymentAsync(
            long studentId,
            CollectPaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<IdempotentResult<PaymentReversalDto>> ReversePaymentAsync(
            long paymentId,
            ReversePaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default);
    }
}
