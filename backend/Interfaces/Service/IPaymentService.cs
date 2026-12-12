using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Utils;
using backend.Models.DTOs;

namespace backend.Interfaces.Service
{
    public interface IPaymentService
    {
        Task<ServiceReturn<StudentPaymentDto>> CollectPaymentAsync(
            long studentId,
            CollectPaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default);

        Task<ServiceReturn<PaymentReversalDto>> ReversePaymentAsync(
            long paymentId,
            ReversePaymentRequest request,
            string? idempotencyKey,
            CancellationToken cancellationToken = default);
    }
}
